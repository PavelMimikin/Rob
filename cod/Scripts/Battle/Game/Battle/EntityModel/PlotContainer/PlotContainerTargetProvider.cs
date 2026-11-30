using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.BattleCharacter;
using Models.Models.BreachEntity;
using Models.Models.PlotContainer;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.PlotContainer
{
	public class PlotContainerTargetProvider : TargetProvider
	{
		private readonly PlotContainerTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleModel _battleModel;

		private readonly UnavailableTargetActionsKeys _unavailable;

		private readonly BreachEntityModel _breachEntity;

		private readonly int _modelEntityId;

		public PlotContainerTargetProvider(PlotContainerModel plotContainerModel, PlotContainerTargetActions targetActions, BattleScreenContent screenContent, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel)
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

		private LocalizedString GetRepairInvalidNotification()
		{
			return null;
		}

		private LocalizedString GetOwnerOrPartyMemberOpenInvalidNotification()
		{
			return null;
		}

		private LocalizedString GetStrangerOpenInvalidNotification()
		{
			return null;
		}

		private LocalizedString GetPerformInvalidNotification(BattleCharacterModel player)
		{
			return null;
		}
	}
}
