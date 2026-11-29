using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.Car.Transmission;

namespace Models.ReferencesProject.Descriptions.Car.Transmission;

public static class CarTransmissionDescriptions
{
	private static readonly Enum<CarTransmissionDescription> _enum;

	public static ReadOnlyEnum<CarTransmissionDescription> Enum => null;

	public static CarTransmissionDescription PoliceCar_1 { get; }

	public static CarTransmissionDescription FukurouSpark_1 { get; }

	public static CarTransmissionDescription FukurouTensa_1 { get; }

	public static CarTransmissionDescription LonghornTitan_1 { get; }

	public static CarTransmissionDescription PoliceLonghornOutrider_1 { get; }

	public static CarTransmissionDescription LonghornWild_1 { get; }

	public static CarTransmissionDescription LonghornVan_1 { get; }

	public static CarTransmissionDescription RoyalE_1 { get; }

	public static CarTransmissionDescription RoyalJ_1 { get; }

	public static CarTransmissionDescription BulettiSoltempra_1 { get; }

	public static CarTransmissionDescription PoliceLonghornWild_1 { get; }

	private static CarTransmissionDescription New(string id, float driveForceAcceleration, float reverseDriveForceAcceleration, float brakeForceAcceleration, long gearShiftDuration, long gearShiftCooldown, IReadOnlyList<CarTransmissionGearDescription> forwardGears)
	{
		return null;
	}
}
