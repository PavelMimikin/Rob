using Models.Models.PlotBuildingDefenseBlockModuleSlotModel;
using Models.Models.SettlementBonus;
using Models.Models.WorldEntities;
using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.Models.PlotBuildingDefenseBlockModuleAdapter
{
	public class PlotBuildingDefenseBlockDefenseModuleAdapter : IPlotBuildingDefenseBlockModuleAdapter<DefenseBlockDefenseModuleDescription>
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly SettlementBonusModel _settlementBonusModel;

		public PlotBuildingDefenseBlockDefenseModuleAdapter(WorldEntitiesModel worldEntitiesModel, SettlementBonusModel settlementBonusModel)
		{
		}

		public bool TryGetSlotModel(int defenseBlockPrivateModelEntityId, DefenseBlockModuleSlotDescription slot, out IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> slotModel)
		{
			slotModel = null;
			return false;
		}

		public bool TryGetItem(IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> slotModel, out InventoryItemDescription item)
		{
			item = null;
			return false;
		}

		public bool CheckSetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> slotModel, InventoryItemDescription item, out bool alreadyContainsSameTypeModule)
		{
			alreadyContainsSameTypeModule = default(bool);
			return false;
		}

		public void SetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> slotModel, InventoryItemDescription item)
		{
		}

		public void UnsetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> slotModel)
		{
		}

		public bool IsSameItems(IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> firstSlotModel, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> secondSlotModel)
		{
			return false;
		}

		private void UpdateDefensePoints(int defenseBlockPrivateModelEntityId)
		{
		}
	}
}
