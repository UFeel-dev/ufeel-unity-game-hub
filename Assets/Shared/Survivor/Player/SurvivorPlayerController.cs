using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Survivor
{
    public sealed class SurvivorPlayerController : SurvivorEntity
    {
        public const float BodyRadius = 16f;

        private const float MouseStopDistance = 16f;
        private const float ArenaMargin = 64f;
        private const float HasteAfterimageInterval = 0.07f;
        private const float ShakeDecay = 2.5f;
        private const float MaximumShakeOffset = 18f;
        private const float KnockbackSpeed = 340f;
        private const float KnockbackDeceleration = 1050f;
        private const float HitFlashSeconds = 0.18f;
        private const float GazeLostStop = 0.5f;

        private static readonly Rgba HasteAfterimageColor = new(1f, 0.9f, 0.35f, 0.5f);
        private static readonly Rgba HitFlashTint = new(1f, 0.52f, 0.48f);
        private static readonly Rgba InvulnerableTint = new(1f, 1f, 1f, 0.45f);

        private readonly SurvivorGazeGrid gazeGrid = new();
        private Vector2 knockbackVelocity;
        private float hitFlashRemaining;
        private float hasteAfterimageTimer;
        private float shake;
        private float gazeLostTime;
        private SurvivorGameManager? manager;
        private SurvivorPart? facingMarker;
        private SurvivorPart? shieldVisual;

        public float MoveSpeed { get; set; } = 240f;

        public Vector2 LookDirection { get; private set; } = SurvivorMath.Right;

        public (float X, float Y)? GazePoint { get; private set; }

        public bool IsMouseControl { get; private set; }

        public (int Column, int Row) GazeCell => (gazeGrid.Column, gazeGrid.Row);

        public float MovementSpeed => MoveSpeed * (manager?.Stats.MoveSpeedMultiplier ?? 1f) * Buffs.MoveSpeedMultiplier;

        public SurvivorPlayerBuffs Buffs { get; } = new();

        public bool IsMovementOverridden { get; private set; }

        public Vector2 Velocity { get; private set; }

        public Vector2? SimulatedMovement { get; set; }

        public Vector2? ScriptedAim { get; set; }

        public Queue<Vector2> ScriptedPoints { get; } = new();

        public Vector2? AimPoint
        {
            get
            {
                if (ScriptedAim.HasValue)
                    return ScriptedAim;

                if (IsMouseControl)
                    return World.Input.MouseWorld;

                return GazePoint is { } gaze ? World.Input.ScreenToWorld(gaze.X, gaze.Y) : null;
            }
        }

        private SurvivorPart FacingMarker => facingMarker ??= Part("FacingMarker");

        private SurvivorPart ShieldVisual => shieldVisual ??= Part("ShieldRing");

        protected override void OnAdded()
        {
            manager = World.Game;
            if (!SurvivorValidation.IsPositive(MoveSpeed) || manager == null)
            {
                HubServices.Log.Failure($"{nameof(SurvivorPlayerController)} needs a game manager and a finite positive movement speed.");
                Processing = false;
                return;
            }

            World.CameraOffset = Vector2.Zero;
            Modulate = Rgba.White;
        }

        protected override void OnRemoved()
        {
            World.Input.ShowCursor(false);
        }

        public override void Tick(float deltaTime)
        {
            if (manager?.IsPlaying != true)
            {
                GazePoint = null;
                gazeGrid.Reset();
                Velocity = Vector2.Zero;
                knockbackVelocity = Vector2.Zero;
                World.CameraOffset = Vector2.Zero;
                return;
            }

            if (HubServices.Keys.Down(KeyAction.FreeMouse))
                SetMouseControl(!IsMouseControl);

            UpdateGaze(deltaTime);
            UpdateShake(deltaTime);
            Buffs.Tick(deltaTime);
            hitFlashRemaining = Math.Max(0f, hitFlashRemaining - deltaTime);
            Modulate = CurrentTint();
            ShieldVisual.Visible = Buffs.Shield > 0;
            if (IsMovementOverridden)
                return;

            Vector2 movement = new(
                KeyAxis(KeyAction.MoveLeft, MenuKey.Left, KeyAction.MoveRight, MenuKey.Right),
                KeyAxis(KeyAction.MoveForward, MenuKey.Up, KeyAction.MoveBack, MenuKey.Down));
            bool padMoves = HubServices.Keys.UsesGamepad && movement != Vector2.Zero;
            if (SimulatedMovement is Vector2 simulated)
                movement = simulated;
            else if (!padMoves && IsMouseControl)
                movement = GetMouseMovement();
            else if (!padMoves && GazePoint.HasValue)
                movement = GazeMovement();

            if (movement.LengthSquared() > 1f)
                movement = movement.Normalized();

            if (movement.LengthSquared() > 0f)
                SetLookDirection(movement);

            Move((movement * MovementSpeed) + knockbackVelocity, deltaTime);
            knockbackVelocity = knockbackVelocity.MoveToward(Vector2.Zero, KnockbackDeceleration * deltaTime);
            LeaveHasteAfterimage(deltaTime, movement);
        }

        public void ResetForRun(Vector2 position)
        {
            knockbackVelocity = Vector2.Zero;
            hitFlashRemaining = 0f;
            shake = 0f;
            Buffs.Reset();
            IsMovementOverridden = false;
            ShieldVisual.Visible = false;
            Position = position;
            Velocity = Vector2.Zero;
            World.CameraOffset = Vector2.Zero;
            World.Input.ShowCursor(IsMouseControl);
            SetLookDirection(SurvivorMath.Right);
            Modulate = Rgba.White;
        }

        public void ApplyHitKnockback(Vector2 direction)
        {
            if (!float.IsFinite(direction.X) || !float.IsFinite(direction.Y))
                throw new ArgumentException("Knockback direction must be finite.", nameof(direction));

            Vector2 impulseDirection = direction.LengthSquared() > 0f ? direction.Normalized() : LookDirection;
            knockbackVelocity = (impulseDirection * KnockbackSpeed) + (knockbackVelocity * 0.2f);
            hitFlashRemaining = HitFlashSeconds;
        }

        public bool TryBeginMovementOverride()
        {
            if (IsMovementOverridden)
                return false;

            IsMovementOverridden = true;
            return true;
        }

        public void MoveOverridden(Vector2 velocity, float deltaTime)
        {
            Move(velocity, deltaTime);
        }

        public void EndMovementOverride()
        {
            IsMovementOverridden = false;
        }

        public void Teleport(Vector2 destination)
        {
            Position = SurvivorArena.ClampInside(destination, ArenaMargin);
            Velocity = Vector2.Zero;
        }

        public void Shake(float strength)
        {
            shake = Math.Max(shake, Math.Clamp(strength, 0f, 1f));
        }

        private static float KeyAxis(KeyAction negative, MenuKey negativeKey, KeyAction positive, MenuKey positiveKey)
        {
            IHubKeys keys = HubServices.Keys;
            float axis = 0f;
            if (keys.Held(positive) || keys.Held(positiveKey))
                axis++;

            if (keys.Held(negative) || keys.Held(negativeKey))
                axis--;

            return axis;
        }

        private void Move(Vector2 velocity, float deltaTime)
        {
            Velocity = velocity;
            Position = SurvivorArena.ClampInside(Position + (velocity * deltaTime), BodyRadius);
        }

        private void UpdateGaze(float deltaTime)
        {
            EyeTrackingResult eyeTracking = HubServices.UFeel.EyeTracking;
            if (eyeTracking.IsTracked && !eyeTracking.AreEyesClosed &&
                float.IsFinite(eyeTracking.GazeX) && float.IsFinite(eyeTracking.GazeY))
            {
                float x = Math.Clamp(eyeTracking.GazeX, -1f, 1f);
                float y = Math.Clamp(eyeTracking.GazeY, -1f, 1f);
                gazeLostTime = 0f;
                GazePoint = (0.5f + (x * 0.5f), 0.5f + (y * 0.5f));
                gazeGrid.Tick(x, y, deltaTime);
                return;
            }

            gazeLostTime += deltaTime;
            if (gazeLostTime < GazeLostStop)
                return;

            GazePoint = null;
            gazeGrid.Reset();
        }

        private void UpdateShake(float deltaTime)
        {
            if (deltaTime <= 0f)
                return;

            shake = Math.Max(0f, shake - (ShakeDecay * deltaTime));
            float offset = shake * shake * MaximumShakeOffset;
            World.CameraOffset = offset > 0f
                ? new Vector2(World.Random.Range(-1f, 1f), World.Random.Range(-1f, 1f)) * offset
                : Vector2.Zero;
        }

        private Vector2 GetMouseMovement()
        {
            Vector2 towardMouse = World.Input.MouseWorld - Position;
            return towardMouse.LengthSquared() <= MouseStopDistance * MouseStopDistance
                ? Vector2.Zero
                : towardMouse.Normalized();
        }

        private void SetMouseControl(bool enabled)
        {
            IsMouseControl = enabled;
            World.Input.ShowCursor(enabled);
        }

        private Vector2 GazeMovement()
        {
            (float x, float y) = gazeGrid.Direction;
            return new Vector2(x, y);
        }

        private void SetLookDirection(Vector2 direction)
        {
            if (direction.LengthSquared() <= 0f)
                return;

            LookDirection = direction.Normalized();
            FacingMarker.Rotation = LookDirection.Angle();
        }

        private Rgba CurrentTint()
        {
            if (hitFlashRemaining > 0f)
                return HitFlashTint;

            return Buffs.IsInvulnerable ? InvulnerableTint : Rgba.White;
        }

        private void LeaveHasteAfterimage(float deltaTime, Vector2 movement)
        {
            hasteAfterimageTimer -= deltaTime;
            if (Buffs.MoveSpeedMultiplier <= 1f || movement.LengthSquared() <= 0f || hasteAfterimageTimer > 0f)
                return;

            hasteAfterimageTimer = HasteAfterimageInterval;
            SurvivorAfterimage.Spawn(World, Position, HasteAfterimageColor);
        }
    }
}
