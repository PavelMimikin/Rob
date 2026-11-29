using Framework.Replication.Enum;
using Models.References.Car;
using Models.References.Utils;

namespace Models.ReferencesProject.Descriptions.Car;

public static class CarSteeringDescriptions
{
	private static readonly Enum<CarSteeringDescription> _enum;

	public static ReadOnlyEnum<CarSteeringDescription> Enum => null;

	public static CarSteeringDescription PoliceCar_1 { get; }

	public static CarSteeringDescription FukurouTensa_1 { get; }

	public static CarSteeringDescription FukurouSpark_1 { get; }

	public static CarSteeringDescription LonghornTitan_1 { get; }

	public static CarSteeringDescription PoliceLonghornOutrider_1 { get; }

	public static CarSteeringDescription LonghornWild_1 { get; }

	public static CarSteeringDescription LonghornVan_1 { get; }

	public static CarSteeringDescription RoyalE_1 { get; }

	public static CarSteeringDescription RoyalJ_1 { get; }

	public static CarSteeringDescription BulettiSoltempra_1 { get; }

	private static CarSteeringDescription New(string id, float maxSteeringAngle, Curve maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve, float steeringAngleChangeSpeed, Curve steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve)
	{
		return null;
	}
}
