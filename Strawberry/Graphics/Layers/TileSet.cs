using Strawberry.Common;
using Strawberry.Math;

namespace Strawberry.Graphics.Layers;

public class TileSet : ReferenceObject
{
    public Texture Texture { get; set; }

    /// <summary>
    /// The size of a single tile in the texture, in pixels.
    /// </summary>
    public Vector2 GridSize { get; set; }

    /// <summary>
    /// The distance of the tile at column 0, row 0 from the top-left corner of
    /// the texture, in pixels. Default is (0, 0).
    /// </summary>
    public Vector2 Offset { get; set; }

    /// <summary>
    /// The empty space between two neighboring tiles in the texture, in pixels.
    /// The source rectangle of the tile at (col, row) starts at
    /// <c>Offset + (col, row) * (GridSize + Separation)</c>. Default is (0, 0).
    /// </summary>
    public Vector2 Separation { get; set; }

    /// <summary>
    /// Computes the source rectangle (left, top, right, bottom) in pixels of the tile
    /// at grid index <paramref name="tileCol"/>, <paramref name="tileRow"/>, taking
    /// <see cref="GridSize"/>, <see cref="Offset"/> and <see cref="Separation"/> into account.
    /// For example, with a 32x32 grid, an offset of (8, 8) and a separation of (2, 2),
    /// tile (2, 1) samples from (76, 44, 108, 76).
    /// </summary>
    /// <param name="tileCol">The column index of the tile in the texture (0-based).</param>
    /// <param name="tileRow">The row index of the tile in the texture (0-based).</param>
    public Rectangle GetTileRectangle(int tileCol, int tileRow)
    {
        float left = Offset.X + tileCol * (GridSize.X + Separation.X);
        float top = Offset.Y + tileRow * (GridSize.Y + Separation.Y);
        return new Rectangle(left, top,  GridSize.X, GridSize.Y);
    }

    /// <summary>
    /// Computes the number of complete tile columns that fit into the texture,
    /// honoring <see cref="Offset"/> and <see cref="Separation"/>. Returns 1 when
    /// the layout does not fit any complete column.
    /// </summary>
    public int GetColumnCount()
    {
        if (Texture == null)
            return 1;

        float stride = GridSize.X + Separation.X;
        if (stride <= 0)
            return 1;

        int cols = (int)((Texture.Width - Offset.X) / stride);
        return System.Math.Max(1, cols);
    }

    /// <summary>
    /// Computes the number of complete tile rows that fit into the texture,
    /// honoring <see cref="Offset"/> and <see cref="Separation"/>. Returns 1 when
    /// the layout does not fit any complete row.
    /// </summary>
    public int GetRowCount()
    {
        if (Texture == null)
            return 1;

        float stride = GridSize.Y + Separation.Y;
        if (stride <= 0)
            return 1;

        int rows = (int)((Texture.Height - Offset.Y) / stride);
        return System.Math.Max(1, rows);
    }
}
