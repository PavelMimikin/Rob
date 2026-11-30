using Game.Battle.Inventory;
using Game.Global.UI;
using Game.Global.Ui;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Entities.Plot.Dialog
{
	public class MoneyLaunderingDialogView : MonoBehaviour
	{
		public enum BankAccountState
		{
			Absent = 0,
			Open = 1
		}

		public enum TabsState
		{
			Deposit = 0,
			Laundering = 1
		}

		[field: SerializeField]
		public InventoryDialogHeaderView Header { get; private set; }

		[field: SerializeField]
		public MoneyLaunderingDepositView Deposit { get; private set; }

		[field: SerializeField]
		public MoneyLaunderingConversionView Conversion { get; private set; }

		[field: SerializeField]
		public MoneyLaunderingOutcomeView Outcome { get; private set; }

		[field: SerializeField]
		public MoneyView CleanCashMoneyView { get; private set; }

		[field: SerializeField]
		public ChosenCompositeButtonView DepositTabButton { get; private set; }

		[field: SerializeField]
		public ChosenCompositeButtonView LaunderingTabButton { get; private set; }

		[field: SerializeField]
		public StateGroup TabStateSwitcher { get; private set; }

		[field: SerializeField]
		public StateGroup BankAccountSwitcher { get; private set; }
	}
}
