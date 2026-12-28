using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;

namespace GameHub.Horror
{
    public sealed class HushGame
    {
        public const float InteractRange = 1.8f;
        public const float InteractCosine = 0.5f;
        public const float ApparitionDistance = 7f;
        public const float ApparitionClosest = 3f;
        public const float ApparitionTime = 0.5f;
        public const float ApparitionBackoff = 0.6f;
        public const float BehindDistance = 4f;
        public const float SoundHeight = 1.2f;
        public const float GrowlInterval = 5f;
        public const float GaspRange = 10f;
        public const float WalkPastDistance = 2.5f;
        public const float LeaveDistance = 1f;
        public const float BlackoutTime = 1.8f;
        public const float CaughtBlackout = 1f;
        public const float WakeGrace = 6f;
        public const float DreadFar = 10f;
        public const float DreadNear = 2f;
        public const float WhisperDistance = 1.1f;
        public const float FarSoundDistance = 8f;
        public const float SideSoundDistance = 3f;
        public const float ShortestAmbient = 18f;
        public const float LongestAmbient = 40f;
        public const float AmbientVolume = 0.45f;
        public const float SpeedSmoothing = 0.2f;
        public const float ShortestPause = 3f;
        public const float LongestPause = 8f;

        private static readonly ScareKind[] SupportedScares = { ScareKind.Sound, ScareKind.Lights, ScareKind.Apparition, ScareKind.Chase };

        private static readonly string[] SoundScares = { HushCue.Knock, HushCue.Scrape, HushCue.Slam, HushCue.Whisper, HushCue.Wail };
        private static readonly string[] AmbientSounds = { HushCue.Creak, HushCue.Knock, HushCue.Scrape, HushCue.Wail };

        private readonly IHushStage stage;
        private readonly List<HushProp> props;
        private readonly Random random;
        private readonly HushFigureAnimator animator;
        private Vector3 lastMonsterFeet;
        private float monsterHeading;
        private float pauseIn = LongestPause;
        private float pauseLeft;
        private float monsterSpeed;
        private float ambientLeft;
        private float apparitionLeft;
        private float growlLeft;
        private float graceLeft;
        private bool exposureHeard;
        private bool calmHeard;

        public HushGame(IHushStage stage, HushLevel level, IAffectSource source, Random random)
        {
            this.stage = stage;
            this.random = random;
            Level = level;
            animator = new HushFigureAnimator(random);
            ambientLeft = NextAmbient();
            props = new List<HushProp>(level.Props);
            Session = new HorrorSession(source, random, SupportedScares);
            Session.ScareRequested += OnScareRequested;
            Brain = new MonsterBrain(level.RoamPoints, random);
        }

        public event Action? Caught;

        public HushLevel Level { get; }

        public HorrorSession Session { get; }

        public MonsterBrain Brain { get; }

        public IReadOnlyList<HushProp> Props => props;

        public HushProp? Focus { get; private set; }

        public HushProp? HidingIn { get; private set; }

        public bool MonsterSees { get; private set; }

        public bool IsOver => Session.Stage == HorrorStage.Ended;

        public bool MonsterFrozen { get; set; }

        public bool Unseen { get; set; }

        public float Dread { get; private set; }

        public float MonsterDistance => MonsterBrain.FlatDistance(stage.MonsterFeet, stage.PlayerFeet);

        public void Tick(float deltaTime, bool interact)
        {
            Session.Tick(deltaTime);
            TickApparition(deltaTime);
            AnimateMonster(deltaTime);
            if (IsOver)
            {
                Quiet();
                return;
            }

            TickAmbient(deltaTime);
            if (Session.State.Startled)
                HearGasp();

            Focus = HidingIn ?? Nearest();
            if (interact && Focus != null)
                Use(Focus);
        }

        public void TickMonster(float deltaTime)
        {
            if (!Brain.IsAwake || IsOver)
                return;

            if (MonsterFrozen)
            {
                stage.DriveMonster(stage.MonsterFeet, 0f, deltaTime);
                return;
            }

            graceLeft = MathF.Max(0f, graceLeft - deltaTime);
            bool alert = graceLeft <= 0f && !Unseen;
            Vector3 target = HidingIn?.Position ?? stage.PlayerFeet;
            MonsterSees = alert && HidingIn == null && stage.MonsterSeesPlayer();
            MonsterSenses senses = new(Flat(stage.MonsterFeet), Flat(target), MonsterSees, Session.IsConcealed, alert ? Session.Atmosphere.HearingRadius : 0f);
            MonsterState before = Brain.State;
            if (Brain.Update(senses, Session.Director.Aggression, deltaTime) && !Unseen)
                OnCaught();

            UpdateGrowl(before, deltaTime);
            ReactToHiding();
            stage.DriveMonster(Brain.Target, Paused(deltaTime) ? 0f : Brain.Speed, deltaTime);
        }

        public void Skip()
        {
            if (Session.Stage == HorrorStage.Prologue)
            {
                Session.EndPrologue();
                return;
            }

            if (Session.Fuses < HorrorSession.FuseCount && props.Find(prop => prop.Kind == HushInteraction.Fuse) is HushProp fuse)
            {
                TakeFuse(fuse);
                return;
            }

            if (props.Find(prop => prop.Kind == HushInteraction.FuseBox) is HushProp box && Session.Stage == HorrorStage.Hunt)
                Use(box);
        }

        public void Use(HushProp target)
        {
            switch (target.Kind)
            {
                case HushInteraction.Fuse:
                    TakeFuse(target);
                    break;
                case HushInteraction.Wardrobe when HidingIn == null:
                    Hide(target);
                    break;
                case HushInteraction.Wardrobe:
                    LeaveHiding(true);
                    break;
                case HushInteraction.FuseBox when Session.RestorePower():
                    stage.PowerOn();
                    stage.PlayAt(HushCue.PowerOn, target.Position);
                    break;
                case HushInteraction.Exit when Session.Stage == HorrorStage.Escape:
                    Session.Escape();
                    stage.FreezePlayer(true);
                    Quiet();
                    break;
            }
        }

        public string Objective()
        {
            return Session.Stage switch
            {
                HorrorStage.Explore or HorrorStage.Hunt when Session.Fuses < HorrorSession.FuseCount
                    => string.Format(CultureInfo.InvariantCulture, "Fuses {0}/{1}", Session.Fuses, HorrorSession.FuseCount),
                HorrorStage.Hunt => "Fuse box",
                HorrorStage.Escape => "Exit",
                _ => string.Empty,
            };
        }

        public string Prompt(string key)
        {
            HushPrompt prompt = CurrentPrompt();
            string action = prompt.Keyed ? $"{key} {prompt.Verb}" : prompt.Verb;
            return prompt.Hint.Length == 0 ? action : $"{prompt.Hint} | {action}";
        }

        public HushPrompt CurrentPrompt()
        {
            if (HidingIn != null)
                return new HushPrompt(Session.Sample.EyesClosed ? string.Empty : "Close your eyes", "Leave", true);
            if (Focus == null)
                return HushPrompt.None;

            return Focus.Kind switch
            {
                HushInteraction.Fuse => new HushPrompt(string.Empty, "Take", true),
                HushInteraction.Wardrobe => new HushPrompt(string.Empty, "Hide", true),
                HushInteraction.FuseBox when Session.Stage == HorrorStage.Hunt && Session.Fuses == HorrorSession.FuseCount => new HushPrompt(string.Empty, "Power on", true),
                HushInteraction.Exit when Session.Stage == HorrorStage.Escape => new HushPrompt(string.Empty, "Escape", true),
                HushInteraction.Exit => new HushPrompt(string.Empty, "Locked", false),
                _ => HushPrompt.None,
            };
        }

        private static float Yaw(Vector3 direction) => MathF.Atan2(-direction.X, -direction.Z);

        private static Vector3 Flat(Vector3 position) => new(position.X, 0f, position.Z);

        private static float BreathVolume(MonsterState state)
        {
            return state switch
            {
                MonsterState.Chase => 1f,
                MonsterState.Search or MonsterState.Investigate => 0.75f,
                MonsterState.Roam => 0.55f,
                _ => 0.35f,
            };
        }

        private void Quiet()
        {
            Focus = null;
            Dread = 0f;
            stage.MonsterBreath(0f);
        }

        private bool Paused(float deltaTime)
        {
            if (Brain.State == MonsterState.Chase)
            {
                pauseLeft = 0f;
                return false;
            }

            pauseIn -= deltaTime;
            if (pauseIn <= 0f)
            {
                pauseIn = HorrorMath.Lerp(ShortestPause, LongestPause, (float)random.NextDouble());
                pauseLeft = HorrorMath.Lerp(0.5f, 1.8f, (float)random.NextDouble());
            }

            pauseLeft -= deltaTime;
            return pauseLeft > 0f;
        }

        private void HearGasp()
        {
            bool roused = Brain.State is MonsterState.Roam or MonsterState.Search;
            if (!roused || MonsterFrozen || Unseen || graceLeft > 0f || HidingIn != null || MonsterDistance > GaspRange)
                return;

            Brain.Alert(Flat(stage.PlayerFeet));
        }

        private float NextAmbient() => HorrorMath.Lerp(ShortestAmbient, LongestAmbient, (float)random.NextDouble());

        private void AnimateMonster(float deltaTime)
        {
            Vector3 feet = stage.MonsterFeet;
            if (deltaTime > 0f)
            {
                float measured = MonsterBrain.FlatDistance(feet, lastMonsterFeet) / deltaTime;
                monsterSpeed = HorrorMath.Approach(monsterSpeed, MathF.Min(measured, MonsterBrain.FastestChase * 1.5f), SpeedSmoothing, deltaTime);
            }

            Vector3 moved = feet - lastMonsterFeet;
            if (deltaTime > 0f && moved.Length() > 0.2f * deltaTime)
                monsterHeading = Yaw(moved);
            lastMonsterFeet = feet;
            if (!Brain.IsAwake)
                return;

            float look = MathF.IEEERemainder(Yaw(stage.PlayerFeet - feet) - monsterHeading, MathF.PI * 2f);
            animator.Update(deltaTime, monsterSpeed, Brain.State, look);
            stage.PoseMonster(animator.Pose);
            stage.MonsterBreath(BreathVolume(Brain.State));
            Dread = HorrorMath.InverseLerp(DreadFar, DreadNear, MonsterDistance);
        }

        private void TickAmbient(float deltaTime)
        {
            if (!Session.IsPlaying)
                return;

            ambientLeft -= deltaTime;
            if (ambientLeft > 0f)
                return;

            ambientLeft = NextAmbient();
            Vector3 point = Level.RoamPoints[random.Next(Level.RoamPoints.Count)];
            string cue = AmbientSounds[random.Next(AmbientSounds.Length)];
            stage.PlayAt(cue, point + new Vector3(0f, SoundHeight, 0f), AmbientVolume);
        }

        private HushProp? Nearest()
        {
            Vector3 forward = HushLevel.Forward(stage.PlayerYaw);
            Vector2 facing = Vector2.Normalize(new Vector2(forward.X, forward.Z));
            Vector3 player = stage.PlayerFeet;
            HushProp? nearest = null;
            float best = InteractRange;
            foreach (HushProp prop in props)
            {
                Vector2 offset = new(prop.Position.X - player.X, prop.Position.Z - player.Z);
                float distance = offset.Length();
                if (distance < best && (distance < 0.3f || Vector2.Dot(offset / distance, facing) >= InteractCosine))
                {
                    nearest = prop;
                    best = distance;
                }
            }

            return nearest;
        }

        private void TakeFuse(HushProp fuse)
        {
            bool firstFuse = Session.Fuses == 0;
            Session.CollectFuse();
            stage.Play(HushCue.Fuse);
            props.Remove(fuse);
            stage.RemoveProp(fuse);
            if (firstFuse)
                WakeMonster();
        }

        private void WakeMonster()
        {
            Vector3 player = stage.PlayerFeet;
            Vector3 farthest = Level.MonsterHome;
            foreach (Vector3 point in Level.RoamPoints)
            {
                if (Vector3.Distance(point, player) > Vector3.Distance(farthest, player))
                    farthest = point;
            }

            stage.PlaceMonster(farthest);
            lastMonsterFeet = farthest;
            Brain.Wake();
            graceLeft = WakeGrace;
            stage.Growl(1f);
        }

        private void Hide(HushProp wardrobe)
        {
            HidingIn = wardrobe;
            exposureHeard = false;
            calmHeard = false;
            Session.BeginHiding();
            stage.FreezePlayer(true);
            stage.MovePlayer(wardrobe.Position, wardrobe.Yaw + MathF.PI);
            if (Brain.IsAwake && Brain.State != MonsterState.Chase)
                Brain.Alert(Flat(wardrobe.Local(new Vector3(0f, 0f, WalkPastDistance))));
        }

        private void LeaveHiding(bool stepOut)
        {
            if (HidingIn == null)
                return;

            if (stepOut)
                stage.MovePlayer(HidingIn.Local(new Vector3(0f, 0f, LeaveDistance)), HidingIn.Yaw);

            HidingIn = null;
            Session.EndHiding();
            stage.FreezePlayer(false);
        }

        private void ReactToHiding()
        {
            if (HidingIn == null || Session.Hiding is not MeditationSession hiding)
                return;

            if (hiding.IsExposed && !exposureHeard)
            {
                exposureHeard = true;
                Brain.Alert(Flat(HidingIn.Position));
                stage.Growl(1f);
            }
            else if (hiding.IsComplete && !calmHeard)
            {
                calmHeard = true;
                Brain.Retreat(Flat(HidingIn.Position));
            }
        }

        private void OnCaught()
        {
            stage.Play(HushCue.Caught);
            stage.Blackout(CaughtBlackout);
            LeaveHiding(false);
            Session.MarkCaught();
            stage.MovePlayer(Level.Spawn, Level.SpawnYaw);
            Brain.Retreat(Flat(Level.Spawn));
            Caught?.Invoke();
        }

        private void UpdateGrowl(MonsterState before, float deltaTime)
        {
            growlLeft -= deltaTime;
            bool hunting = Brain.State is MonsterState.Chase or MonsterState.Investigate;
            if ((Brain.State == MonsterState.Chase && before != MonsterState.Chase) || (hunting && growlLeft <= 0f))
            {
                stage.Growl(Brain.State == MonsterState.Chase ? 1f : 0.6f);
                growlLeft = GrowlInterval;
            }
        }

        private void OnScareRequested(ScareKind kind)
        {
            switch (kind)
            {
                case ScareKind.Lights:
                    stage.Blackout(BlackoutTime);
                    stage.PlayAt(random.NextDouble() < 0.5 ? HushCue.Whisper : HushCue.Creak, Behind(WhisperDistance));
                    break;
                case ScareKind.Sound:
                    PlaySoundScare(SoundScares[random.Next(SoundScares.Length)]);
                    break;
                case ScareKind.Apparition:
                    ShowApparition();
                    break;
                case ScareKind.Chase:
                    Brain.Alert(Flat(stage.PlayerFeet));
                    stage.Growl(1f);
                    break;
            }
        }

        private Vector3 Behind(float distance = BehindDistance)
        {
            return stage.PlayerFeet - (HushLevel.Forward(stage.PlayerYaw) * distance) + new Vector3(0f, SoundHeight, 0f);
        }

        private Vector3 Beside(float distance)
        {
            Vector3 forward = HushLevel.Forward(stage.PlayerYaw);
            Vector3 side = new(-forward.Z, 0f, forward.X);
            float sign = random.NextDouble() < 0.5 ? -1f : 1f;
            return stage.PlayerFeet + (side * (distance * sign)) + new Vector3(0f, SoundHeight, 0f);
        }

        private void PlaySoundScare(string cue)
        {
            switch (cue)
            {
                case HushCue.Whisper:
                    stage.PlayAt(cue, Behind(WhisperDistance) + new Vector3(0f, 0.4f, 0f), 0.9f);
                    break;
                case HushCue.Scrape:
                    stage.PlayAt(cue, Beside(SideSoundDistance));
                    break;
                case HushCue.Wail:
                case HushCue.Slam:
                    stage.PlayAt(cue, Behind(FarSoundDistance));
                    break;
                default:
                    stage.PlayAt(cue, Behind());
                    break;
            }
        }

        private void ShowApparition()
        {
            float clear = stage.ClearDistanceAhead(ApparitionDistance);
            float distance = clear < ApparitionDistance ? clear - ApparitionBackoff : ApparitionDistance;
            if (distance < ApparitionClosest)
            {
                PlaySoundScare(HushCue.Whisper);
                return;
            }

            stage.PoseApparition(HushFigureAnimator.Apparition());
            stage.ShowApparition(Flat(stage.PlayerFeet + (HushLevel.Forward(stage.PlayerYaw) * distance)), true);
            apparitionLeft = ApparitionTime;
            stage.Play(HushCue.Sting, 0.6f);
        }

        private void TickApparition(float deltaTime)
        {
            if (apparitionLeft <= 0f)
                return;

            apparitionLeft -= deltaTime;
            if (apparitionLeft <= 0f)
                stage.ShowApparition(Vector3.Zero, false);
        }
    }
}
