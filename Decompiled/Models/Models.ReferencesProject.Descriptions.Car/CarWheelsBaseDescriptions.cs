using Framework.Replication.Enum;
using Models.References.Car;

namespace Models.ReferencesProject.Descriptions.Car;

public static class CarWheelsBaseDescriptions
{
	private static readonly Enum<CarWheelsBaseDescription> _enum;

	public static ReadOnlyEnum<CarWheelsBaseDescription> Enum => null;

	public static CarWheelsBaseDescription PoliceCar_1 { get; }

	public static CarWheelsBaseDescription PoliceLonghornOutrider_1 { get; }

	public static CarWheelsBaseDescription FukurouSpark_1 { get; }

	public static CarWheelsBaseDescription FukurouSpark_2 { get; }

	public static CarWheelsBaseDescription FukurouTensa_1 { get; }

	public static CarWheelsBaseDescription FukurouTensa2 { get; }

	public static CarWheelsBaseDescription LonghornTitan_1 { get; }

	public static CarWheelsBaseDescription LonghornTitan_2 { get; }

	public static CarWheelsBaseDescription LonghornWild_1 { get; }

	public static CarWheelsBaseDescription LonghornVan_1 { get; }

	public static CarWheelsBaseDescription RoyalE_1 { get; }

	public static CarWheelsBaseDescription RoyalJ_1 { get; }

	public static CarWheelsBaseDescription BulettiSoltempra_1 { get; }

	private static CarWheelsBaseDescription New(string id, float wheelBaseLength, float wheelBaseWidth, float wheelBaseOffsetZ)
	{
		return null;
	}
}
