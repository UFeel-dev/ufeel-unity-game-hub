using System.Numerics;

namespace GameHub.Common
{
    public interface IUiPointer : IPointer
    {
        Vector2 Screen { get; }

        bool CursorVisible { get; }

        void Tick();

        bool IsOver(IUiNode node);

        float DistanceTo(IUiNode node);
    }
}
