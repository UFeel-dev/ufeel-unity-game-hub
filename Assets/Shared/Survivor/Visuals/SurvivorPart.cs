using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorPart
    {
        public SurvivorPart(string name)
        {
            Name = name;
        }

        public string Name { get; }

        public Vector2 Position { get; set; }

        public float Rotation { get; set; }

        public Vector2 Scale { get; set; } = Vector2.One;

        public Rgba Modulate { get; set; } = Rgba.White;

        public bool Visible { get; set; } = true;

        public int ZIndex { get; set; }

        public float Spin { get; set; }

        public SurvivorShape? Shape { get; set; }

        public List<SurvivorPart> Children { get; } = new();

        public SurvivorPart Clone()
        {
            SurvivorPart copy = new(Name)
            {
                Position = Position,
                Rotation = Rotation,
                Scale = Scale,
                Modulate = Modulate,
                Visible = Visible,
                ZIndex = ZIndex,
                Spin = Spin,
                Shape = Shape?.Clone(),
            };
            foreach (SurvivorPart child in Children)
                copy.Children.Add(child.Clone());

            return copy;
        }

        public SurvivorPart? Find(string name)
        {
            if (Name == name)
                return this;

            foreach (SurvivorPart child in Children)
            {
                if (child.Find(name) is SurvivorPart found)
                    return found;
            }

            return null;
        }

        public void Tick(float deltaTime, SurvivorWorld world, Matrix3x2 parent, bool emit)
        {
            Rotation += Spin * deltaTime;
            if (!Visible)
                return;

            Matrix3x2 global = Matrix3x2.CreateScale(Scale) * Matrix3x2.CreateRotation(Rotation) * Matrix3x2.CreateTranslation(Position) * parent;
            if (Shape is SurvivorEmitterShape emitter)
                emitter.Tick(deltaTime, world, global, emit);

            foreach (SurvivorPart child in Children)
                child.Tick(deltaTime, world, global, emit);
        }

        public void Draw(ISurvivorCanvas canvas, SurvivorEntity owner)
        {
            if (!Visible)
                return;

            canvas.PushTransform(Position, Rotation, Scale);
            canvas.PushModulate(Modulate);
            foreach (SurvivorPart child in Children)
            {
                if (child.ZIndex < 0)
                    child.Draw(canvas, owner);
            }

            Shape?.Draw(canvas, owner);
            foreach (SurvivorPart child in Children)
            {
                if (child.ZIndex >= 0)
                    child.Draw(canvas, owner);
            }

            canvas.PopModulate();
            canvas.PopTransform();
        }
    }
}
