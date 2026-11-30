using Core;
using Core.Pool;
using Core.Updater;
using Models.Models.CollectionTableModel;
using Models.References.Collection;

namespace Game.Battle.CollectionDialog
{
	public class CollectionSlotsDataUpdater : UpdaterPoolItem, IUpdater
	{
		private CollectionInventoryModel _collectionInventoryModel;

		private ICollectionTableModel _collectionModel;

		private EnumValue<CollectionTableSlotDescription> _collectionTableSlot;

		private CollectionDescription _wasCollection;

		public CollectionSlotsDataUpdater Init(CollectionInventoryModel collectionInventoryModel, ICollectionTableModel collectionModel, EnumValue<CollectionTableSlotDescription> collectionTableSlot)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateSlots()
		{
		}

		private void UpdateSlotsHasCount()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
