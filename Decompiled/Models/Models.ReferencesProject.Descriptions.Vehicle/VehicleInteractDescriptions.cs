using Framework.Replication.Enum;
using Models.References.Vehicle;

namespace Models.ReferencesProject.Descriptions.Vehicle;

public static class VehicleInteractDescriptions
{
	private static readonly Enum<VehicleInteractDescription> _enum;

	public static ReadOnlyEnum<VehicleInteractDescription> Enum => null;

	public static VehicleInteractDescription Default { get; }

	public static VehicleInteractDescription Truck { get; }

	private static VehicleInteractDescription New(string id, float subscribeOffsetDistance)
	{
		return null;
	}
}
