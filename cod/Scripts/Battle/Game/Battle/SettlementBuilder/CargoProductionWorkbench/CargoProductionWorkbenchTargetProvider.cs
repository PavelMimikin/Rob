using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Player;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Clan.Model;
using Game.Targets;
using Models.Models.CargoProductionWorkbench;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.Settlement;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench
{
	public class CargoProductionWorkbenchTargetProvider : TargetActionsProvider
	{
		private readonly CargoProductionWorkbenchTargetActions _actions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CargoProductionWorkbenchModel _model;

		private readonly UnavailableTargetActionsKeys _unavailable;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly IPartyMemberAccessModel _partyMemberAccessModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly SettlementModel _settlementModel;

		private readonly ClanModel _clanModel;

		private readonly int _entityId;

		public CargoProductionWorkbenchTargetProvider(CargoProductionWorkbenchModel model, CargoProductionWorkbenchTargetActions actions, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}

		private void ValidatePutCargo(PlayerEntityModel player, List<ITargetAction> actions)
		{
		}

		private void ValidateStopProcess(PlayerEntityModel player, List<ITargetAction> actions)
		{
		}

		private void ValidateOpenBuilder(PlayerEntityModel player, List<ITargetAction> actions)
		{
		}

		private bool InvalidCommonConditions(PlayerEntityModel player, bool hasAccess, out LocalizedString notify)
		{
			notify = null;
			return false;
		}

		private bool RequiresStopConfirmation(PlayerEntityModel player)
		{
			return false;
		}

		private bool HasAccessTo(PlayerEntityModel player)
		{
			return false;
		}

		private bool IsClanMemberOwnerOfPlotSlot()
		{
			return false;
		}
	}
}
