using System.Collections.Generic;
using Game.Battle.Entities.Plot;
using Game.Battle.EntityModel.Player;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.MoneyWorkbenchModel;
using Models.Models.SettlementHelperModel;

namespace Game.Battle.EntityModel.Plot
{
	internal class CashLootNodeTargetProvider : TargetActionsProvider
	{
		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly CashLootNodeTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IMoneyWorkbenchModel _moneyWorkbench;

		private readonly ClientMoneyWorkbenchModel _moneyWorkbenchModel;

		private readonly IPartyMemberAccessModel _partyMemberAccessModel;

		private readonly int _entityId;

		private readonly LocalizationKeys _localizationKeys;

		public CashLootNodeTargetProvider(ISettlementHelperModel settlementHelperModel, CashLootNodeTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, IMoneyWorkbenchModel moneyWorkbench, ClientMoneyWorkbenchModel moneyWorkbenchModel, IPartyMemberAccessModel partyMemberAccessModel, int entityId, LocalizationKeys localizationKeys)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}

		private void SetKnockoutValidity(TargetAction action, bool isKnockedOut)
		{
		}

		private void SetTakeCashValidity(TargetAction action, bool isKnockedOut, int dirtyAmount, PlayerEntityModel player)
		{
		}
	}
}
