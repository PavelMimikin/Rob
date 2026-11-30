using System.Collections.Generic;
using Game.Battle.Inventory;
using Game.Global;
using Game.Global.UI;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.EntityModel.Roulette.RouletteInventoryDialog
{
	public class RouletteInventoryDialogView : MonoBehaviour, ITakeAllView
	{
		public enum RouletteTab
		{
			CashToChip = 0,
			ChipToCash = 1,
			Inventory = 2
		}

		[field: SerializeField]
		public List<ChosenTabView<RouletteTab>> NavigationTabs { get; private set; }

		[field: SerializeField]
		public EnumStateElement<RouletteTab> State { get; private set; }

		[field: Header("Barter")]
		[field: SerializeField]
		public RectTransform RecipeParent { get; private set; }

		[field: SerializeField]
		public NoWheelScrollRect Scroll { get; private set; }

		[field: SerializeField]
		public CompositeButtonView ExchangeButton { get; private set; }

		[field: Header("Inventory")]
		[field: SerializeField]
		public ScrolledCellsUiView InventoryCellsUiView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView TakeAllButton { get; private set; }

		[field: SerializeField]
		public NewContentIndicatorView HasItemsIndicatorView { get; private set; }

		public void SetTakeAllButtonInteractable(bool isInteractable)
		{
		}
	}
}
