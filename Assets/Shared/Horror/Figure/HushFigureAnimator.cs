using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Horror
{
    public sealed class HushFigureAnimator
    {
        public const float Hunch = -0.4f;
        public const float HeadTilt = 0.3f;
        public const float GazeLimit = 1.4f;

        private const float WalkSpeed = 1.3f;
        private const float BlendTime = 0.25f;
        private const float SnapTime = 0.04f;
        private const float GazeTime = 1.6f;

        private readonly Vector3[] pose = new Vector3[HushFigure.JointCount];
        private readonly Random random;
        private float time;
        private float phase;
        private float walk;
        private float chase;
        private float search;
        private float gaze;
        private float twitch;
        private float twitchTarget;
        private float twitchLeft;
        private float lurch;
        private float lurchLeft;

        public HushFigureAnimator(Random random)
        {
            this.random = random;
            Update(0f, 0f, MonsterState.Roam, 0f);
        }

        public IReadOnlyList<Vector3> Pose => pose;

        public static Vector3[] Apparition()
        {
            Vector3[] still = new Vector3[HushFigure.JointCount];
            still[HushFigure.Spine] = new Vector3(Hunch * 0.6f, 0f, 0f);
            still[HushFigure.Neck] = new Vector3(0.1f, 0f, 0f);
            still[HushFigure.Head] = new Vector3(0.15f, 0f, 0.75f);
            still[HushFigure.Jaw] = new Vector3(-0.35f, 0f, 0f);
            still[HushFigure.ShoulderLeft] = new Vector3(0.05f, 0f, -0.05f);
            still[HushFigure.ShoulderRight] = new Vector3(0.9f, 0f, 0.15f);
            still[HushFigure.ElbowRight] = new Vector3(0.3f, 0f, 0f);
            return still;
        }

        public void Update(float deltaTime, float speed, MonsterState state, float look)
        {
            time += deltaTime;
            walk = HorrorMath.Approach(walk, HorrorMath.Clamp01(speed / WalkSpeed), BlendTime, deltaTime);
            chase = HorrorMath.Approach(chase, state == MonsterState.Chase ? 1f : 0f, BlendTime, deltaTime);
            search = HorrorMath.Approach(search, state == MonsterState.Search ? 1f : 0f, BlendTime * 2f, deltaTime);
            phase += speed * deltaTime * 2.2f;
            bool snapped = Twitch(deltaTime);
            Lurch(deltaTime);

            float scan = 0.9f * search * MathF.Sin(time * 0.7f);
            float wanted = Math.Clamp(look, -GazeLimit, GazeLimit) + scan;
            gaze = snapped ? wanted : HorrorMath.Approach(gaze, wanted, chase > 0.5f ? BlendTime : GazeTime, deltaTime);

            float sway = MathF.Sin(phase) * walk;
            float breath = MathF.Sin(time * 1.1f);
            float tremor = 0.03f * MathF.Sin(time * 13f) * MathF.Sin(time * 2.3f);
            float reach = chase * (1.15f + (0.25f * lurch));

            pose[HushFigure.Hips] = new Vector3(0.04f * walk, 0f, 0.04f * sway);
            pose[HushFigure.Spine] = new Vector3(Hunch - (0.3f * chase) - (0.2f * lurch) + (0.025f * breath), 0.05f * sway, -0.06f);
            pose[HushFigure.Neck] = new Vector3(0.1f + (0.35f * chase), 0f, 0f);
            pose[HushFigure.Head] = new Vector3(0.15f * chase, gaze, (HeadTilt * (1f - chase)) + twitch);
            pose[HushFigure.Jaw] = new Vector3(-0.1f - (0.03f * breath) - (chase * (0.35f + (0.2f * lurch))), 0f, 0f);
            pose[HushFigure.ShoulderLeft] = new Vector3(0.05f + (reach * 1.15f), 0f, -0.06f - (0.1f * chase));
            pose[HushFigure.ElbowLeft] = new Vector3(0.05f + (0.1f * chase), 0f, 0f);
            pose[HushFigure.ShoulderRight] = new Vector3(0.18f + reach + (0.6f * search), 0f, 0.05f + tremor);
            pose[HushFigure.ElbowRight] = new Vector3(0.25f + (0.3f * chase) + tremor, 0f, 0f);
            pose[HushFigure.HipLeft] = Vector3.Zero;
            pose[HushFigure.HipRight] = Vector3.Zero;
            pose[HushFigure.KneeLeft] = Vector3.Zero;
            pose[HushFigure.KneeRight] = Vector3.Zero;
        }

        private bool Twitch(float deltaTime)
        {
            twitchLeft -= deltaTime;
            bool snapped = false;
            if (twitchLeft <= 0f)
            {
                snapped = random.NextDouble() < 0.5;
                twitchTarget = snapped ? ((float)random.NextDouble() - 0.5f) * 1.2f : 0f;
                float wait = HorrorMath.Lerp(0.8f, 3.5f, (float)random.NextDouble());
                twitchLeft = chase > 0.5f ? wait * 0.35f : wait;
            }

            twitch = HorrorMath.Approach(twitch, twitchTarget, SnapTime, deltaTime);
            return snapped;
        }

        private void Lurch(float deltaTime)
        {
            lurchLeft -= deltaTime;
            if (lurchLeft <= 0f)
            {
                lurch = 1f;
                lurchLeft = HorrorMath.Lerp(0.3f, 1.1f, (float)random.NextDouble());
            }

            lurch = HorrorMath.Approach(lurch, 0f, BlendTime, deltaTime);
        }
    }
}
