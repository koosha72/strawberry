using Strawberry.Math;

namespace Strawberry.Graphics.Layers;

public class TileSet : ReferenceObject
{
    public Texture Texture { get; set; }

    public Vector2 GridSize { get; set; }
}