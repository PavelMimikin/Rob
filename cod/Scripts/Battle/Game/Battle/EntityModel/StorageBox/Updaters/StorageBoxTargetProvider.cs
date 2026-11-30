using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Common;
using Game.Targets;
using Models.Models.BattleCharacter;
using Models.Models.BreachEntity;
using Models.Models.StorageBox;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.StorageBox.Updaters
{
	public class StorageBoxTargetProvider : TargetProvider
	{
		private readonly StorageBoxTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleModel _battleModel;

		private readonly UnavailableTargetActionsKeys _unavailable;

		private readonly BreachEntityModel _breachEntity;

		private readonly LocalizedString _breachUnavailableByItem;

		private readonly int _modelEntityId;

		public StorageBoxTargetProvider(StorageBoxModel storageBoxModel, StorageBoxTargetActions targetActions, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private ITargetAction GetSelfOwnerTargetAction()
		{
			return null;
		}

		private ITargetAction GetPartyMemberOwnerTargetAction()
		{
			return null;
		}

		private ITargetAction GetStrangerTargetAction()
		{
			return null;
		}

		private LocalizedString GetOwnerOrPartyMemberOpenInvalidNotification()
		{
			return null;
		}

		private LocalizedString GetBreachInvalidNotification()
		{
			return null;
		}

		private LocalizedString GetRepairInvalidNotification()
		{
			return null;
		}

		private LocalizedString GetPerformInvalidNotification(BattleCharacterModel player)
		{
			return null;
		}
	}
}
