using System;
using UFeel;

namespace GameHub.Common
{
    public sealed class HandMenuInput
    {
        public const float WakeSeconds = 0.6f;
        public const float BackSeconds = 0.8f;
        public const float SleepSeconds = 3f;
        public const float AimStrength = 0.6f;
        public const float AimSeconds = 0.4f;
        public const float DragSlack = 0.03f;
        public const float DragStepWidth = 0.04f;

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
        }

        public void Sleep()
        {
            IsAwake = false;
            Hand = null;
            Point = null;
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
            Point = Hand == null ? null : (Hand.PointerX, Hand.PointerY);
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
            if (hand == null && hands.Primary is { } other)
            {
                Follow(other);
                hand = other;
            }

            Hand = hand;
            if (hand == null)
            {
                Point = null;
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
                dragOrigin = (hand.PointerX, hand.PointerY);
                dragSteps = 0;
                dragging = false;
            }

            aimTime = hand.PinchStrength >= AimStrength ? aimTime + deltaTime : 0f;
            if (Held)
            {
                TickDrag(hand);
                return;
            }

            if (!Pressed && (aimTime <= 0f || aimTime >= AimSeconds))
                Point = (hand.PointerX, hand.PointerY);
        }

        private void TickDrag(Hand hand)
        {
            (float X, float Y) offset = (hand.PointerX - dragOrigin.X, hand.PointerY - dragOrigin.Y);
            dragging |= MathF.Abs(offset.X) > DragSlack || MathF.Abs(offset.Y) > DragSlack;
            if (dragging)
                Point = (aim.X + offset.X, aim.Y + offset.Y);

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
            Point = (hand.PointerX, hand.PointerY);
            Release();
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
