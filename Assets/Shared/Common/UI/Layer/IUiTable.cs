using System.Collections.Generic;

namespace GameHub.Common
{
    public interface IUiTable : IUiNode
    {
        int Count { get; }

        int Selected { get; }

        int VisibleRows { get; }

        bool Interactive { get; set; }

        bool HasFocus { get; set; }

        bool AllowBack { get; set; }

        bool Wraps { get; set; }

        bool PlaysSounds { get; set; }

        void SetRows(IReadOnlyList<TableRow> rows, int selected);

        void SetRow(int index, TableRow row);

        void SelectRow(int index);

        TableEvent HandleInput(float deltaTime, IUiPointer mouse);

        void Tick(float deltaTime);
    }
}
