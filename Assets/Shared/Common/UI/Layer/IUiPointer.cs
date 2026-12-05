using System.Numerics;

namespace GameHub.Common
{
    public interface IUiPointer : IPointer
    {
        Vector2 Screen { get; }

        void Tick();

        bool IsOver(IUiNode node);
    }
}
