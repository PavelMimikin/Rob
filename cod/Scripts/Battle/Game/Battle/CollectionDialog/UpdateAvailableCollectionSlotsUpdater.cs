using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Models.Models.CollectionTableModel;
using Models.References.Collection;

namespace Game.Battle.CollectionDialog
{
	public class UpdateAvailableCollectionSlotsUpdater : UpdaterPoolItem, IUpdater
	{
		private ICollectionTableModel _collectionTableModel;

		private HashSet<CollectionTableSlotDescription> _availableSlots;

		public UpdateAvailableCollectionSlotsUpdater Init(ICollectionTableModel collectionTableModel, HashSet<CollectionTableSlotDescription> availableSlots)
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
