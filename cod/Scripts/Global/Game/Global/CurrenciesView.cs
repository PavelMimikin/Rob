using Game.Global.BattlePass;
using Game.Global.Prison;
using Game.Global.Ui;
using UnityEngine;
using Utils.UiState;

namespace Game.Global
{
	public class CurrenciesView : MonoBehaviour
	{
		[field: SerializeField]
		public TermImprisonmentView TermImprisonmentView { get; private set; }

		[field: SerializeField]
		public MoneyView CryptoMoneyView { get; private set; }

		[field: SerializeField]
		public MoneyView CleanMoneyView { get; private set; }

		[field: SerializeField]
		public MoneyView CopSalaryView { get; private set; }

		[field: SerializeField]
		public MoneyView ClanCashView { get; private set; }

		[field: SerializeField]
		public MoneyView DirtyCashView { get; private set; }

		[field: SerializeField]
		public BattlePassCurrencyView BattlePassCurrencyView { get; private set; }

		[field: SerializeField]
		public EnumStateElement<MoneyView.MovingState> MovingState { get; private set; }
	}
}
