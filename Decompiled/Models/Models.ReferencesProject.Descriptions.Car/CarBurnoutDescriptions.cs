using Framework.Replication.Enum;
using Models.References.Car;

namespace Models.ReferencesProject.Descriptions.Car;

public static class CarBurnoutDescriptions
{
	private static readonly Enum<CarBurnoutDescription> _enum;

	public static ReadOnlyEnum<CarBurnoutDescription> Enum => null;

	public static CarBurnoutDescription PoliceCar_1 { get; }

	public static CarBurnoutDescription FukurouTensa_1 { get; }

	public static CarBurnoutDescription FukurouSpark_1 { get; }

	public static CarBurnoutDescription LonghornTitan_1 { get; }

	public static CarBurnoutDescription PoliceLonghornOutrider_1 { get; }

	public static CarBurnoutDescription LonghornWild_1 { get; }

	public static CarBurnoutDescription LonghornVan_1 { get; }

	public static CarBurnoutDescription RoyalE_1 { get; }

	public static CarBurnoutDescription RoyalJ_1 { get; }

	public static CarBurnoutDescription BulettiSoltempra_1 { get; }

	private static CarBurnoutDescription New(string id, float burnoutStartMaxLinearVelocity, float burnoutStartMaxAngularVelocity, float burnoutMaxLinearVelocity, float burnoutMaxAngularVelocity, float torqueAcceleration, float rotationAxisPairFrictionStiffness, float outerFrictionStiffness)
	{
		return null;
	}
}
