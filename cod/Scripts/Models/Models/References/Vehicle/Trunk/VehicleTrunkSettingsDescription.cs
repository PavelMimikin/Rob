using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.VehicleTrunk;
using Models.References.CargoInventory;

namespace Models.References.Vehicle.Trunk
{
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

		public static Vector3 GetVehicleTrunkWorldPosition([In][IsReadOnly] ref Vector3 trunkLocalPosition, [In][IsReadOnly] ref Vector3 vehiclePivotPosition, [In][IsReadOnly] ref Quaternion vehiclePivotOrientation)
		{
			return default(Vector3);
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
}
