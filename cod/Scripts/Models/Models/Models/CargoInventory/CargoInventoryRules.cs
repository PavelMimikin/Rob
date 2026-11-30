using Models.Models.CargoInventorySlot;
using Models.References.Cargo;

namespace Models.Models.CargoInventory
{
	public static class CargoInventoryRules
	{
		public static int MoveCargoInventoryItems(CargoInventoryModel fromInventory, CargoInventoryModel toInventory)
		{
			return 0;
		}

		public static void ClearInventory(CargoInventoryModel cargoInventoryModel)
		{
		}

		public static bool IsEmpty(CargoInventoryModel cargoInventoryModel)
		{
			return false;
		}

		public static bool TryGetSlotWithCargo(CargoInventoryModel cargoInventoryModel, CargoDescription cargoDescription, out CargoInventorySlotModel slotModel)
		{
			slotModel = null;
			return false;
		}
	}
}
