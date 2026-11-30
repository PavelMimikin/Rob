using Core.Updater;
using Game.Battle.EntityModel.StorageBox.Views;

namespace Game.Battle.EntityModel.StorageBox
{
	public class StorageBoxAnimationUpdater : IUpdater
	{
		private readonly StorageBoxView _storageBoxView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly int _inventoryEntityId;

		public StorageBoxAnimationUpdater(StorageBoxView storageBoxView, IBattleEntitiesModel battleEntitiesModel, int InventoryEntityId)
		{
		}

		public void Update()
		{
		}

		private bool IsStorageBoxOpened(int id)
		{
			return false;
		}
	}
}
