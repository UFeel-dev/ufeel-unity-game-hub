using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public abstract class SurvivorEntity
    {
        private SurvivorWorld? world;

        public SurvivorWorld World => world ?? throw new System.InvalidOperationException($"{GetType().Name} is not in a world.");

        public bool IsActive => world != null && !IsRemoved;

        public bool IsRemoved { get; private set; }

        public Vector2 Position { get; set; }

        public float Rotation { get; set; }

        public Vector2 Scale { get; set; } = Vector2.One;

        public Rgba Modulate { get; set; } = Rgba.White;

        public bool Visible { get; set; } = true;

        public int Layer { get; set; }

        public bool Processing { get; set; } = true;

        public bool IsRunEntity { get; set; }

        public SurvivorPart? Visual { get; set; }

        public float RotationDegrees
        {
            get => Rotation * 180f / SurvivorMath.Pi;
            set => Rotation = value * SurvivorMath.Pi / 180f;
        }

        internal int Order { get; set; }

        public void Remove()
        {
            if (IsRemoved)
                return;

            IsRemoved = true;
            world?.QueueRemoval(this);
        }

        public virtual void Tick(float deltaTime)
        {
        }

        public virtual void Draw(ISurvivorCanvas canvas)
        {
        }

        protected SurvivorPart Part(string name)
        {
            return Visual?.Find(name) ?? throw new System.InvalidOperationException($"{GetType().Name} has no part {name}.");
        }

        internal void Attach(SurvivorWorld owner)
        {
            world = owner;
            IsRemoved = false;
            OnAdded();
        }

        internal void Detach() => OnRemoved();

        protected virtual void OnAdded()
        {
        }

        protected virtual void OnRemoved()
        {
        }
    }
}
