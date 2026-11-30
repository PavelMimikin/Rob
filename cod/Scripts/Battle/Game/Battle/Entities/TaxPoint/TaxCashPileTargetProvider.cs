using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Player;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.SettlementCash;

namespace Game.Battle.Entities.TaxPoint
{
	public class TaxCashPileTargetProvider : TargetProvider
	{
		private readonly TaxCashPileTargetActions _actions;

		private readonly SettlementCashModel _settlementCashModel;

		private readonly BattleModel _battleModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public TaxCashPileTargetProvider(TaxCashPileTargetActions actions, SettlementCashModel settlementCashModel, BattleModel battleModel, UnavailableTargetActionsKeys unavailableKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private bool CanTakeMoney(PlayerEntityModel player)
		{
			return false;
		}
	}
}
