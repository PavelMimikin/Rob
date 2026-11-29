using System.Numerics;
using References.Attributes;

namespace Models.References.Door;

[BinarySerializable]
public class SwingDoorPartDescription
{
	public DoorPartDescription DoorPartDescription { get; }

	public float OpeningAngleDegrees { get; }

	public Quaternion OpeningForwardRotation { get; }

	public SwingDoorPartDescription(DoorPartDescription doorPartDescription, float openingAngleDegrees)
	{
	}
}
