namespace GameHub.Common
{
    /// <summary>Points are normalized to the screen, origin top-left.</summary>
    public interface IGazeRows
    {
        int Selected { get; }

        /// <returns>The row under the point, -1 without one.</returns>
        int RowAt(float x, float y);

        (float X, float Y) RowCenter(int row);

        void SelectRow(int row);
    }
}
