using Models.Models.PlotBuildingDefenseBlockModuleSlotModel;
using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.Models.PlotBuildingDefenseBlockModuleAdapter
{
	public interface IPlotBuildingDefenseBlockModuleAdapter<TModuleDescription>
	{
		bool TryGetSlotModel(int defenseBlockPrivateModelEntityId, DefenseBlockModuleSlotDescription slot, out IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel);

		bool TryGetItem(IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel, out InventoryItemDescription item);

		bool CheckSetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel, InventoryItemDescription item, out bool alreadyContainsSameTypeModule);

		void SetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel, InventoryItemDescription item);

		void UnsetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel);

		bool IsSameItems(IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> firstSlotModel, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> secondSlotModel);
	}
}
