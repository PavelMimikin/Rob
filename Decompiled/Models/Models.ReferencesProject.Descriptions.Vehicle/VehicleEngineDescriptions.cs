using Framework.Replication.Enum;
using Models.References.Vehicle;

namespace Models.ReferencesProject.Descriptions.Vehicle;

public static class VehicleEngineDescriptions
{
	private static readonly Enum<VehicleEngineDescription> _enum;

	public static ReadOnlyEnum<VehicleEngineDescription> Enum => null;

	public static VehicleEngineDescription Car { get; }

	public static VehicleEngineDescription PoliceCar { get; }

	public static VehicleEngineDescription PoliceLonghornWild { get; }

	public static VehicleEngineDescription PoliceLonghornOutrider { get; }

	public static VehicleEngineDescription FukurouSpark { get; }

	public static VehicleEngineDescription FukurouTensa { get; }

	public static VehicleEngineDescription LonghornTitan { get; }

	public static VehicleEngineDescription LonghornWild { get; }

	public static VehicleEngineDescription LonghornVan { get; }

	public static VehicleEngineDescription RoyalE { get; }

	public static VehicleEngineDescription RoyalJ { get; }

	public static VehicleEngineDescription BulettiSoltempra { get; }

	public static VehicleEngineDescription Helicopter { get; }

	private static VehicleEngineDescription New(string id, long startDuration, long stopDuration, float minNormalizedSpeedForHandling)
	{
		return null;
	}
}
