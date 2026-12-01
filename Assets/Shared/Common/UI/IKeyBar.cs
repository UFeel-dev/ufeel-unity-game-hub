using System.Collections.Generic;

namespace GameHub.Common
{
    public interface IKeyBar
    {
        void SetVisible(bool visible);

        void SetHints(IReadOnlyList<KeyHint> hints);

        /// <returns>The action of the clicked hint, 0 without a click.</returns>
        int Clicked(IPointer mouse);
    }
}
