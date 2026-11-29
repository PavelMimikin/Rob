using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Models.References.Vehicle;

namespace Models.References.Car.CarTypes;

public class CarWheels : IReadOnlyList<VehicleWheelDescription>, IEnumerable<VehicleWheelDescription>, IEnumerable, IReadOnlyCollection<VehicleWheelDescription>
{
	public Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace { get; }

	public IReadOnlyList<VehicleWheelDescription> Values { get; }

	public VehicleWheelDescription FlWheel => null;

	public VehicleWheelDescription FrWheel => null;

	public VehicleWheelDescription BlWheel => null;

	public VehicleWheelDescription BrWheel => null;

	public float DistanceFromCenterOfMassToForwardAxle { get; }

	public float DistanceFromCenterOfMassToBackwardAxle { get; }

	public float EffectiveStaticModifierForForwardWheels { get; }

	public float EffectiveStaticModifierForBackwardWheels { get; }

	public float EffectiveStaticLoadOnForwardWheel { get; }

	public float EffectiveStaticLoadOnBackwardWheel { get; }

	public float EffectiveStaticMassOnForwardWheel { get; }

	public float EffectiveStaticMassOnBackwardWheel { get; }

	public float VerticalDistanceFromPivotToGroundInRest { get; }

	public float HeightFromGroundInRest { get; }

	public float VerticalLocalCenterFromGroundInRestRelativeToPivot { get; }

	public int Count => 0;

	public VehicleWheelDescription this[int index] => null;

	public CarWheels(CarPhysics carPhysics, VehicleSuspensionDescription suspensionDescription)
	{
	}

	public IEnumerator<VehicleWheelDescription> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
