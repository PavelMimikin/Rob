using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.PlotSlot;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Door
{
	public class BuilderDoorTargetProvider : TargetProvider
	{
		private readonly BattleModel _battleModel;

		private readonly BuilderDoorEntityModel _entityModel;

		private readonly BuilderDoorTargetActions _actions;

		private readonly UnityRaycastTargetOptions _raycastTargetOptions;

		private readonly INow _now;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly PlotSlotModel _plotSlotModel;

		public BuilderDoorTargetProvider(BattleModel battleModel, BattleScreenContent screenContent, BuilderDoorEntityModel entityModel, BuilderDoorTargetActions actions, PlotSlotModel plotSlotModel)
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

		private ITargetAction GetStrangerTargetAction()
		{
			return null;
		}

		private ITargetAction GetOpenCloseTargetAction(bool hasAccess)
		{
			return null;
		}

		private LocalizedString GetDoorActionNotification(bool hasAccess)
		{
			return null;
		}

		private LocalizedString GetPerformNotification()
		{
			return null;
		}
	}
}
