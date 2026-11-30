using Core.Updater;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class GroupsInventoryItemsModelUpdater : IUpdater
	{
		private readonly ChangedSlotsInventoryModel _changedSlotsModel;

		private readonly GroupsInventoryItemsModel _groupsInventoryItemsModel;

		private InventoryItemDescription _currentItem;

		public GroupsInventoryItemsModelUpdater(ChangedSlotsInventoryModel changedSlotsModel, GroupsInventoryItemsModel groupsInventoryItemsModel)
		{
		}

		public void Update()
		{
		}
	}
}
