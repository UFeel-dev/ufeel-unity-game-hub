using System.Collections.Generic;

namespace GameHub.Common
{
    public interface IKeyBar
    {
        void SetVisible(bool visible);

        void SetHints(IReadOnlyList<KeyHint> hints);

        int Clicked(IPointer mouse);
    }
}
