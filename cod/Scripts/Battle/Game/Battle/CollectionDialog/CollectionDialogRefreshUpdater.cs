using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Inventory;
using Models.Models.CollectionTableModel;

namespace Game.Battle.CollectionDialog
{
	public class CollectionDialogRefreshUpdater : UpdaterPoolItem, IUpdater
	{
		private CollectionDialogView _view;

		private ICollectionTableModel _collectionTableModel;

		private CurrentInventoryModel.CollectionTable _currentInventoryModel;

		private INow _now;

		public CollectionDialogRefreshUpdater Init(CollectionDialogView view, ICollectionTableModel collectionTableModel, CurrentInventoryModel.CollectionTable currentInventoryModel, INow now)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
