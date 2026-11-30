using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Player;
using Game.Battle.Target;
using Game.Common;
using Game.Targets;
using Models.Models.BattleCharacter;
using Models.Models.BreachEntity;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.SettlementHelperModel;
using Models.Models.Shelving;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Shelving
{
	public class ShelvingTargetProvider : TargetProvider
	{
		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly ShelvingModel _shelvingModel;

		private readonly ShelvingTargetActions _targetActions;

		private readonly BattleModel _battleModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly IPartyMemberAccessModel _partyMemberAccessModel;

		private readonly UnityRaycastTargetOptions _targetOptions;

		private readonly UnavailableTargetActionsKeys _unavailable;

		private readonly LocalizedString _breachUnavailableByItem;

		private readonly BreachEntityModel _breachEntity;

		private readonly int _modelEntityId;

		public ShelvingTargetProvider(BattleModel battleModel, ISettlementHelperModel settlementHelperModel, ShelvingModel shelvingModel, ShelvingTargetActions targetActions, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UnavailableTargetActionsKeys unavailableKeys, IPartyMemberAccessModel partyMemberAccessModel)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private ITargetAction GetOpenAndRepairTargetAction(BattleCharacterModel serverModel)
		{
			return null;
		}

		private ITargetAction GetOpenTargetAction(BattleCharacterModel serverModel)
		{
			return null;
		}

		private ITargetAction GetBreachOrOpenTargetAction(BattleCharacterModel serverModel)
		{
			return null;
		}

		private LocalizedString GetIsKnockedNotification(BattleCharacterModel serverModel)
		{
			return null;
		}

		private LocalizedString GetPutCargoInvalidNotification(PlayerEntityModel player)
		{
			return null;
		}

		private LocalizedString GetBreachInvalidNotification(BattleCharacterModel serverModel)
		{
			return null;
		}

		private LocalizedString GetTakeCargoInvalidNotification()
		{
			return null;
		}

		private LocalizedString GetRepairInvalidNotification(BattleCharacterModel serverModel)
		{
			return null;
		}

		private LocalizedString GetPerformInvalidNotification(BattleCharacterModel serverModel)
		{
			return null;
		}
	}
}
