using System;
using System.Collections.Generic;
using Core;
using Game.Battle.Inventory;
using Game.Global;
using Models.References.Collection;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using Utils.UiState;

namespace Game.Battle.CollectionDialog
{
	public class CollectionDialogView : MonoBehaviour
	{
		[Serializable]
		public class CollectionTabView
		{
			private CollectionTableSlotDescription _tabDescription;

			[field: SerializeField]
			public TabView<IdentifiedProperty<CollectionTableSlotDescription>> Tab { get; private set; }

			[field: SerializeField]
			public GameObject Notification { get; private set; }

			public CollectionTableSlotDescription TabDescription
			{
				get
				{
					return null;
				}
			}
		}

		private enum CollectionStateType
		{
			Available = 0,
			Unavailable = 1
		}

		public enum RefreshCollectionStateType
		{
			Active = 0,
			Inactive = 1,
			Hide = 2
		}

		[SerializeField]
		private TextLabel<int> _timeInfo;

		[SerializeField]
		public EnumStateElement<RefreshCollectionStateType> RefreshCollectionState;

		[SerializeField]
		private EnumStateElement<CollectionStateType> _collectionState;

		[field: SerializeField]
		public InventoryDialogHeaderView Header { get; private set; }

		[field: SerializeField]
		public InventoryDialogFooterView Footer { get; private set; }

		[field: SerializeField]
		public List<CollectionTabView> Tabs { get; private set; }

		[field: SerializeField]
		public ScrolledCellsUiView CellsUiView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView RefreshButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CollectButton { get; private set; }

		[field: SerializeField]
		private TextLabel<LocalizedString> RequiredText { get; set; }

		public void SetUnavailable(LocalizedString requireItem)
		{
		}

		public void SetAvailable()
		{
		}

		public void SetTime(long time)
		{
		}
	}
}
