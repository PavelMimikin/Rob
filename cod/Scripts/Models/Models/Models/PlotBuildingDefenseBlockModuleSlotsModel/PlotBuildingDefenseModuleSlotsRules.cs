using Models.Inventory.ItemActionModel;
using Models.Models.PlotBuildingDefenseBlockModuleAdapter;
using Models.Models.PlotBuildingDefenseBlockModuleSlotModel;
using Models.References.Inventory;

namespace Models.Models.PlotBuildingDefenseBlockModuleSlotsModel
{
	public static class PlotBuildingDefenseModuleSlotsRules
	{
		public static bool CheckMoveFromInventoryToDefenseBlockSlot<TModuleDescription>(int defenseBlockPrivateModelEntityId, IItemActionModel itemActionModel, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel, IPlotBuildingDefenseBlockModuleAdapter<TModuleDescription> adapter, out InventoryItemDescription inventoryItem, out bool isUnset, out bool alreadyContainsSameTypeModule)
		{
			inventoryItem = null;
			isUnset = default(bool);
			alreadyContainsSameTypeModule = default(bool);
			return false;
		}

		public static bool CheckMoveFromDefenseBlockSlotToInventory<TModuleDescription>(IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel, IItemActionModel itemActionModel, IPlotBuildingDefenseBlockModuleAdapter<TModuleDescription> adapter, out InventoryItemDescription inventoryItem, out bool isSet)
		{
			inventoryItem = null;
			isSet = default(bool);
			return false;
		}

		public static bool CheckUnsetDefenseModuleSlot<TModuleDescription>(IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel)
		{
			return false;
		}

		public static bool CheckSwapInventoryWithDefenseBlockSlot<TModuleDescription>(int defenseBlockPrivateModelEntityId, IItemActionModel itemActionModel, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel, IPlotBuildingDefenseBlockModuleAdapter<TModuleDescription> adapter, out InventoryItemDescription inventoryItem, out bool alreadyContainsSameTypeModule)
		{
			inventoryItem = null;
			alreadyContainsSameTypeModule = default(bool);
			return false;
		}

		public static bool CheckSwapDefenseModuleSlots<TModuleDescription>(IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> firstSlotModel, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> secondSlotModel)
		{
			return false;
		}
	}
}
