using System.Collections.Generic;
using Game.Battle.Trunk.Cargo;
using Game.Battle.Ui;
using Game.Global;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Trunk
{
	public class TrunkDialogView : ExternalInventoryDialogView
	{
		public enum TrunkTab
		{
			Baggage = 0,
			Cargo = 1
		}

		[SerializeField]
		private StateElementBase _trunkTabsState;

		[SerializeField]
		private TextLabel<int> _itemsCount;

		[SerializeField]
		private TextLabel<int> _cargosCount;

		[field: SerializeField]
		public CargoInventoryTabView CargoInventoryTabView { get; private set; }

		[field: SerializeField]
		public List<ChosenTabView<TrunkTab>> NavigationTabs { get; private set; }

		public TrunkTab CurrentTab
		{
			get
			{
				return TrunkTab.Baggage;
			}
		}

		public void SetItemsCount(int count)
		{
		}

		public void SetCargosCount(int count)
		{
		}

		public void SetTab(TrunkTab tab)
		{
		}
	}
}
