using System.Numerics;
using References.Attributes;

namespace Models.References.Door;

[BinarySerializable]
public class SlideDoorPartDescription
{
	public DoorPartDescription DoorPartDescription { get; }

	public Vector3 SlideOffset { get; }

	public SlideDoorPartDescription(DoorPartDescription doorPartDescription, Vector3 slideOffset)
	{
	}
}
