using System.Collections.Generic;
using System.Numerics;

namespace Models.References.Vehicle;

public class VehicleWheelDescription
{
	public bool IsForward { get; }

	public bool IsLeft { get; }

	public Vector3 LinkLocalOffsetFromCenterOfMass { get; }

	public VehicleWheelDescription(bool isForward, bool isLeft, Vector3 linkLocalOffsetFromCenterOfMass)
	{
	}

	public static IReadOnlyList<VehicleWheelDescription> CalculateWheelsFromWheelBase(in Vector3 centerOfMassToWheelBaseCenterOffsetInLocalSpace, float wheelBaseWidth, float wheelBaseLength)
	{
		return null;
	}
}
