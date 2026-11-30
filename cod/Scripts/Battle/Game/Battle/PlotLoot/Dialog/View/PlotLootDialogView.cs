using System.Collections.Generic;
using Game.Battle.Inventory;
using Game.Battle.Trunk.Cargo;
using Game.Global;
using UI;
using UI.Paginator;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.PlotLoot.Dialog.View
{
	public abstract class PlotLootDialogView : MonoBehaviour
	{
		[SerializeField]
		private StateGroup _tabsStateGroup;

		[SerializeField]
		private TextLabel<int> _itemsCountLabel;

		[SerializeField]
		private TextLabel<int> _cargosCountLabel;

		[field: Header("Tabs")]
		[field: SerializeField]
		public List<ChosenTabView<PlotLootTab>> NavigationTabs { get; private set; }

		[field: Header("Information")]
		[field: SerializeField]
		public InventoryDialogHeaderView Header { get; private set; }

		[field: SerializeField]
		public PaginatorView Paginator { get; private set; }

		[field: SerializeField]
		public ScrolledCellsUiView InventoryCellsView { get; private set; }

		[field: SerializeField]
		public CargoInventoryTabView CargoCellsView { get; private set; }

		public void SetTab(PlotLootTab tab)
		{
		}

		public void SetLootCount(PlotLootTab lootTab, int count)
		{
		}
	}
}
