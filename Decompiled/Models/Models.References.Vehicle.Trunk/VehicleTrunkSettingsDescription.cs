using System.Numerics;
using Models.Models.VehicleTrunk;
using Models.References.CargoInventory;

namespace Models.References.Vehicle.Trunk;

public static class VehicleTrunkSettingsDescription
{
	public static int GetVehicleTrunkEntityId(int vehicleEntityId)
	{
		return 0;
	}

	public static int GetVehicleEntityId(int vehicleTrunkEntityId)
	{
		return 0;
	}

	public static Vector3 GetVehicleTrunkWorldPosition(in Vector3 trunkLocalPosition, in Vector3 vehiclePivotPosition, in Quaternion vehiclePivotOrientation)
	{
		return default;
	}

	public static int GetVehicleTrunkCargoInventorySlotEntityId(VehicleTrunkModel trunkModel, CargoInventorySlotDescription slotDescription)
	{
		return 0;
	}

	public static int GetVehicleTrunkCargoInventorySlotEntityId(int trunkEntityId, CargoInventorySlotDescription slotDescription)
	{
		return 0;
	}
}
