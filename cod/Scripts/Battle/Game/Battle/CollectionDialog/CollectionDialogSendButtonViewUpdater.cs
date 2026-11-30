using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Models.Models.CollectionTableModel;
using Models.References.Collection;
using UI;

namespace Game.Battle.CollectionDialog
{
	public class CollectionDialogSendButtonViewUpdater : UpdaterPoolItem, IUpdater
	{
		private CompositeButtonView _buttonView;

		private ICollectionTableModel _collectionTableModel;

		private EnumValue<CollectionTableSlotDescription> _collectionTableSlot;

		private HashSet<CollectionTableSlotDescription> _availableCollectionTableSlots;

		public CollectionDialogSendButtonViewUpdater Init(CompositeButtonView buttonView, ICollectionTableModel collectionTableModel, EnumValue<CollectionTableSlotDescription> collectionTableSlot, HashSet<CollectionTableSlotDescription> availableCollectionTableSlots)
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
