using ColorTheme;
using Content.ContentWrappers;
using Game.Battle.Inventory.Slot;
using SharedType;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Inventory
{
	public class InventoryItemCostView : MonoBehaviour, IItemEnoughMoneyView, IComponentContent
	{
		[SerializeField]
		private GraphicsPalette _currentAmountPalette;

		[SerializeField]
		private TextLabel<Money> _currentMoney;

		[SerializeField]
		private EnumStateElement<MoneyType> _moneyState;

		[SerializeField]
		private ColorStyleViewDescription _moneyColor;

		public void ClearView()
		{
		}

		public void SetMonetState(MoneyType moneyType)
		{
		}

		public void ShowCurrency(bool value)
		{
		}

		public void SetCurrentCount(Money amount)
		{
		}

		public void SetEnoughMoney(bool enough)
		{
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
