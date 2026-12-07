using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public interface ISurvivorTableScreen : ISurvivorScreen
    {
        public const int Back = -1;

        int Selected { get; }

        void SetInfo(string text);

        void SetRows(IReadOnlyList<TableRow> rows);
    }
}
