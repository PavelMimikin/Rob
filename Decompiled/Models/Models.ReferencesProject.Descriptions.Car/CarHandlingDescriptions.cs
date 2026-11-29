using Framework.Replication.Enum;
using Models.References.Car;

namespace Models.ReferencesProject.Descriptions.Car;

public static class CarHandlingDescriptions
{
	private static readonly Enum<CarHandlingDescription> _enum;

	public static ReadOnlyEnum<CarHandlingDescription> Enum => null;

	public static CarHandlingDescription PoliceCar_1 { get; }

	public static CarHandlingDescription PoliceLonghornOutrider_1 { get; }

	public static CarHandlingDescription FukurouSpark_1 { get; }

	public static CarHandlingDescription FukurouTensa_1 { get; }

	public static CarHandlingDescription LonghornTitan_1 { get; }

	public static CarHandlingDescription LonghornWild_1 { get; }

	public static CarHandlingDescription LonghornVan_1 { get; }

	public static CarHandlingDescription RoyalE_1 { get; }

	public static CarHandlingDescription RoyalJ_1 { get; }

	public static CarHandlingDescription BulettiSoltempra_1 { get; }

	public static CarHandlingDescription PoliceLonghornWild_1 { get; }

	private static CarHandlingDescription New(string id, float driveAxleBias, float brakeAxleBias, float handBreakAcceleration, float forwardMaxVelocity, float backwardMaxVelocity, float accelerationWindowMaxVelocity, float parkingVelocity, float parkingStopVelocity, int parkingMaxDuration, float flipMaxLinearVelocity, float flipMaxAngularVelocity, float driftingLateralLinearVelocityRatioOnBackAxis)
	{
		return null;
	}
}
