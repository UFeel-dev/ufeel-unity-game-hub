using System;
using System.Numerics;
using UFeel;

namespace GameHub.Common
{
    public sealed class HandMenuInput
    {
        public const float WakeSeconds = 0.6f;
        public const float BackSeconds = 0.8f;
        public const float SleepSeconds = 3f;
        public const float GapSeconds = 0.25f;
        public const float AimStrength = 0.6f;
        public const float AimSeconds = 0.4f;
        public const float DragSlack = 0.03f;
        public const float DragStepWidth = 0.04f;

        private const float CatchUpSeconds = 0.12f;

        private readonly Glide glide = new(Glide.PointerSeconds);
        private int glideId;
        private (float X, float Y)? target;
        private (float X, float Y) lag;
        private int handId;
        private uint pinchCount;
        private float palmTime;
        private float fistTime;
        private float awayTime;
        private float aimTime;
        private (float X, float Y) aim;
        private (float X, float Y) dragOrigin;
        private int dragSteps;
        private bool dragging;
        private bool wentBack;

        public bool IsAwake { get; private set; }

        public Hand? Hand { get; private set; }

        public (float X, float Y)? Point { get; private set; }

        public bool Pressed { get; private set; }

        public bool Held { get; private set; }

        public bool Back { get; private set; }

        public int DragSteps { get; private set; }

        public float WakeProgress => Math.Min(palmTime / WakeSeconds, 1f);

        public float BackProgress => Math.Min(fistTime / BackSeconds, 1f);

        public void Tick(float deltaTime, HandTrackingResult hands)
        {
            Pressed = false;
            Back = false;
            DragSteps = 0;
            if (IsAwake)
                TickAwake(deltaTime, hands);
            else
                TickAsleep(deltaTime, hands);
            MovePoint(deltaTime);
        }

        public void Sleep()
        {
            IsAwake = false;
            Hand = null;
            target = null;
            Point = null;
            glide.Reset();
            Pressed = false;
            Back = false;
            DragSteps = 0;
            palmTime = 0f;
            Release();
        }

        private static Hand? OpenPalm(HandTrackingResult hands)
        {
            foreach (Hand hand in hands.Hands)
            {
                if (hand.Gesture == HandGesture.OpenPalm)
                    return hand;
            }

            return null;
        }

        private void TickAsleep(float deltaTime, HandTrackingResult hands)
        {
            Hand? palm = OpenPalm(hands);
            Hand = palm ?? hands.Primary;
            target = Hand == null ? null : (Hand.PointerX, Hand.PointerY);
            palmTime = palm != null && palm.Id == handId ? palmTime + deltaTime : 0f;
            if (palm == null)
                return;

            handId = palm.Id;
            if (palmTime < WakeSeconds)
                return;

            IsAwake = true;
            awayTime = 0f;
            palmTime = 0f;
            Follow(palm);
        }

        private void TickAwake(float deltaTime, HandTrackingResult hands)
        {
            Hand? hand = hands.Find(handId);
            if (hand == null && Hand != null && awayTime + deltaTime < GapSeconds)
            {
                awayTime += deltaTime;
                return;
            }

            if (hand == null && hands.Primary is { } other)
            {
                Follow(other);
                hand = other;
            }

            Hand = hand;
            if (hand == null)
            {
                target = null;
                Release();
                awayTime += deltaTime;
                if (awayTime >= SleepSeconds)
                    Sleep();
                return;
            }

            awayTime = 0f;
            TickPinch(deltaTime, hand);
            TickFist(deltaTime, hand);
        }

        private void TickPinch(float deltaTime, Hand hand)
        {
            bool wasHeld = Held;
            Pressed = hand.PinchCount != pinchCount;
            Held = hand.IsPinching;
            pinchCount = hand.PinchCount;
            if (Pressed || (Held && !wasHeld))
            {
                aim = Point ?? (hand.PointerX, hand.PointerY);
                target = aim;
                glide.Stop(new Vector2(aim.X, aim.Y));
                dragOrigin = (hand.PointerX, hand.PointerY);
                dragSteps = 0;
                dragging = false;
            }

            aimTime = hand.PinchStrength >= AimStrength ? aimTime + deltaTime : 0f;
            bool aiming = aimTime > 0f && aimTime < AimSeconds && hand.Gesture != HandGesture.Fist;
            if (Held)
                TickDrag(hand);
            else if (!Pressed && !aiming)
                CatchUp(deltaTime, hand);

            if (target is { } point)
                lag = (point.X - hand.PointerX, point.Y - hand.PointerY);
        }

        private void CatchUp(float deltaTime, Hand hand)
        {
            float left = MathF.Exp(-deltaTime / CatchUpSeconds);
            target = (hand.PointerX + (lag.X * left), hand.PointerY + (lag.Y * left));
        }

        private void TickDrag(Hand hand)
        {
            (float X, float Y) offset = (hand.PointerX - dragOrigin.X, hand.PointerY - dragOrigin.Y);
            dragging |= MathF.Abs(offset.X) > DragSlack || MathF.Abs(offset.Y) > DragSlack;
            if (dragging)
                target = (aim.X + offset.X, aim.Y + offset.Y);

            int steps = (int)(offset.X / DragStepWidth);
            DragSteps = steps - dragSteps;
            dragSteps = steps;
        }

        private void TickFist(float deltaTime, Hand hand)
        {
            if (hand.Gesture != HandGesture.Fist || Held)
            {
                fistTime = 0f;
                wentBack = false;
                return;
            }

            fistTime += deltaTime;
            if (wentBack || fistTime < BackSeconds)
                return;

            wentBack = true;
            Back = true;
        }

        private void Follow(Hand hand)
        {
            handId = hand.Id;
            pinchCount = hand.PinchCount;
            target = (hand.PointerX, hand.PointerY);
            lag = default;
            Release();
        }

        private void MovePoint(float deltaTime)
        {
            if (Hand is not { } hand || target is not { } point)
            {
                Point = null;
                glide.Reset();
                return;
            }

            if (hand.Id != glideId)
                glide.Reset();
            glideId = hand.Id;
            Vector2 position = glide.Follow(new Vector2(point.X, point.Y), deltaTime);
            Point = (position.X, position.Y);
        }

        private void Release()
        {
            Held = false;
            dragging = false;
            wentBack = false;
            fistTime = 0f;
            aimTime = 0f;
        }
    }
}
