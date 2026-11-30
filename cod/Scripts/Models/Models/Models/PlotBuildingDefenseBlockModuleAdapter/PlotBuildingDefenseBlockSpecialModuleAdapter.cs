using Models.Models.PlotBuildingDefenseBlockModuleSlotModel;
using Models.Models.WorldEntities;
using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.Models.PlotBuildingDefenseBlockModuleAdapter
{
	public class PlotBuildingDefenseBlockSpecialModuleAdapter : IPlotBuildingDefenseBlockModuleAdapter<DefenseBlockSpecialModuleDescription>
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		public PlotBuildingDefenseBlockSpecialModuleAdapter(WorldEntitiesModel worldEntitiesModel)
		{
		}

		public bool TryGetSlotModel(int defenseBlockPrivateModelEntityId, DefenseBlockModuleSlotDescription slot, out IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> slotModel)
		{
			slotModel = null;
			return false;
		}

		public bool TryGetItem(IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> slotModel, out InventoryItemDescription item)
		{
			item = null;
			return false;
		}

		public bool CheckSetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> slotModel, InventoryItemDescription item, out bool alreadyContainsSameTypeModule)
		{
			alreadyContainsSameTypeModule = default(bool);
			return false;
		}

		public void SetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> slotModel, InventoryItemDescription item)
		{
		}

		public void UnsetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> slotModel)
		{
		}

		public bool IsSameItems(IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> firstSlotModel, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> secondSlotModel)
		{
			return false;
		}

		private bool ContainsSameTypeModules(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> ignoreSlotModel, DefenseBlockSpecialModuleTypeDescription type)
		{
			return false;
		}
	}
}
