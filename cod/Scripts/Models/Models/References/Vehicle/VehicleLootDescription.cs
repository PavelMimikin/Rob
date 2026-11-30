using System.Numerics;
using Models.Models.VehicleLootEntityInventory;
using Models.References.CargoInventory;
using Models.References.Interact;

namespace Models.References.Vehicle
{
	public static class VehicleLootDescription
	{
		public const int MaxCount = 50;

		public const long LootRemoveDelay = 300000L;

		public static InteractDescription InteractDescription
		{
			get
			{
				return null;
			}
		}

		public static Vector3 InteractPosition
		{
			get
			{
				return default(Vector3);
			}
		}

		public static int GetVehicleLootInventoryCargoInventorySlotEntityId(VehicleLootEntityInventoryModel lootInventoryModel, CargoInventorySlotDescription slotDescription)
		{
			return 0;
		}

		public static int GetVehicleLootInventoryCargoInventorySlotEntityId(int lootInventoryEntityId, CargoInventorySlotDescription slotDescription)
		{
			return 0;
		}
	}
}
