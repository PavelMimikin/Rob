using System.Collections.Generic;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Party;
using Game.Targets;
using Models.Models.BattleCharacter;
using Models.Models.InteractRaycast;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.CopJob
{
	public class CopJobTargetProvider : TargetActionsProvider
	{
		private readonly PartyModel _partyModel;

		private readonly BattleModel _battleModel;

		private readonly CopJobTargetActions _actions;

		private readonly CopJobView _view;

		private readonly LocalizedString _talkInappropriateRoleNotify;

		private readonly TalkViewDescriptions _talkViewDescriptions;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly LocalizationKeys _localizationKeys;

		private readonly bool _hasPoliceBadgeRepository;

		private readonly InteractRaycastModel _interactRaycastModel;

		public CopJobTargetProvider(GlobalModel globalModel, BattleModel battleModel, CopJobTargetActions actions, BattleScreenContent content, CopJobView view, InteractRaycastModel interactRaycastModel)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}

		private void ValidateChangeRoleAction(TargetAction action)
		{
		}

		private void ValidateManageEquipAction(BattleCharacterModel player)
		{
		}

		private void ValidatePoliceBadgeRepositoryAction(BattleCharacterModel player)
		{
		}

		private void ValidateGetCopPaidAction(BattleCharacterModel player)
		{
		}
	}
}
