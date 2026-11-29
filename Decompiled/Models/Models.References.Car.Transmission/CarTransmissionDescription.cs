using System.Collections.Generic;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car.Transmission;

[BinarySerializable]
public class CarTransmissionDescription : MyEnumItem
{
	public IReadOnlyList<CarTransmissionGearDescription> ForwardGears { get; }

	public float DriveForceAcceleration { get; }

	public float ReverseDriveForceAcceleration { get; }

	public float BrakeForceAcceleration { get; }

	public long GearShiftDuration { get; }

	public long GearShiftCooldown { get; }

	public CarTransmissionDescription(string id, int index, float driveForceAcceleration, float reverseDriveForceAcceleration, float brakeForceAcceleration, long gearShiftDuration, long gearShiftCooldown, IReadOnlyList<CarTransmissionGearDescription> forwardGears)
		: base(null, 0)
	{
	}
}
