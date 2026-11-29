using System.Numerics;
using References.Attributes;

namespace Models.References.Builder;

[BinarySerializable]
public class PlotConstructionSlotDescription
{
	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public PlotConstructionSlotDescription(Vector3 position, Quaternion orientation)
	{
	}
}
