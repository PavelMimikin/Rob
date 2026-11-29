using Framework.Replication.Enum;
using Models.References.Car;
using Models.References.Utils;

namespace Models.ReferencesProject.Descriptions.Car;

public static class CarTireFrictionDescriptions
{
	private static readonly Enum<CarTireFrictionDescription> _enum;

	public static ReadOnlyEnum<CarTireFrictionDescription> Enum => null;

	public static CarTireFrictionDescription PoliceCar_1 { get; }

	public static CarTireFrictionDescription FukurouSpark_1 { get; }

	public static CarTireFrictionDescription FukurouTensa_1 { get; }

	public static CarTireFrictionDescription LonghornTitan_1 { get; }

	public static CarTireFrictionDescription LonghornTitan_2 { get; }

	public static CarTireFrictionDescription PoliceLonghornOutrider_1 { get; }

	public static CarTireFrictionDescription LonghornWild_1 { get; }

	public static CarTireFrictionDescription LonghornVan_1 { get; }

	public static CarTireFrictionDescription RoyalE_1 { get; }

	public static CarTireFrictionDescription RoyalJ_1 { get; }

	public static CarTireFrictionDescription BulettiSoltempra_1 { get; }

	private static CarTireFrictionDescription New(string id, float fwFrictionStiffness, float bwFrictionStiffness, Curve fwLongFrictionCurve, Curve bwLongFrictionCurve, Curve fwLatFrictionCurve, Curve bwLatFrictionCurve, float frictionForceApplyOffsetYAlongLinkDirection, float maxSlipRatio, float slipRatioSlippingThreshold, float fwBlockFrictionStiffness, float bwBlockFrictionStiffness)
	{
		return null;
	}
}
