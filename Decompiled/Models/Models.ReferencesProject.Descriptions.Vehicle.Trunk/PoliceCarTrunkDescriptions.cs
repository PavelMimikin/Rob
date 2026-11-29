using Framework.Replication.Enum;
using Models.References.Vehicle.Trunk;

namespace Models.ReferencesProject.Descriptions.Vehicle.Trunk;

public static class PoliceCarTrunkDescriptions
{
	private static readonly Enum<PoliceCarTrunkDescription> _enum;

	public static ReadOnlyEnum<PoliceCarTrunkDescription> Enum => null;

	public static PoliceCarTrunkDescription PoliceCar { get; }

	public static PoliceCarTrunkDescription PoliceLonghornWild { get; }

	public static PoliceCarTrunkDescription PoliceLonghornOutrider { get; }

	private static PoliceCarTrunkDescription New(string id, CarTrunkDescription carTrunk)
	{
		return null;
	}
}
