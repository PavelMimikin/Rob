using System.Numerics;
using References.Attributes;

namespace Models.References.Plot;

[BinarySerializable]
public class PlotCollectionTableDescription
{
	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public PlotCollectionTableDescription(Vector3 position, Quaternion orientation)
	{
	}
}
