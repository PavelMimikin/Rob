using System;
using System.Numerics;
using Models.References.Door;
using References.Attributes;

namespace Models.References.Plot;

[BinarySerializable]
public class PlotDoorDescription
{
	public Func<DoorDescription> DoorDescriptionFunc { get; }

	public DoorDescription DoorDescription => null;

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public DoorOpenDirection OpenDirection { get; }

	public PlotDoorDescription(Func<DoorDescription> doorDescriptionFunc, Vector3 position, Quaternion orientation, DoorOpenDirection openDirection)
	{
	}
}
