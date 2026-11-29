using System.Numerics;
using References.Attributes;

namespace Models.References.Vehicle.Seat;

[BinarySerializable]
public class VehicleSeatDescription
{
	public int Type { get; }

	public Vector3 LocalPosition { get; }

	public Vector3 LocalExitPosition { get; }

	public bool IsDriver { get; }

	public bool CanChangeRadio { get; }

	public VehicleSeatDescription(int type, in Vector3 localPosition, in Vector3 localExitPosition)
	{
	}

	private bool IsFlagSet(int flag)
	{
		return false;
	}
}
