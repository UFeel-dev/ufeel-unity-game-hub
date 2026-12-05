using System.Collections.Generic;

namespace GameHub.Common
{
    public sealed record TableRow(IReadOnlyList<TableCell> Cells, bool Enabled = true);
}
