using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Door;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.PlotSlot;
using Models.Models.WindowBlinds;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Door.Updaters
{
	public class BuilderDoorWithBlindsTargetProvider : TargetProvider
	{
		private readonly BattleModel _battleModel;

		private readonly BattleScreenContent _screenContent;

		private readonly BuilderDoorEntityModel _entityModel;

		private readonly WindowBlindsModel _windowBlindsModel;

		private readonly BuilderDoorWithBlindsTargetActions _actions;

		private readonly UnityCastTargetSubsystemChecker _checker;

		private readonly INow _now;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly PlotSlotModel _plotSlotModel;

		private TargetCheckerHitResult _targetCheckerHitResult;

		public BuilderDoorWithBlindsTargetProvider(BattleModel battleModel, BattleScreenContent screenContent, BuilderDoorEntityModel entityModel, WindowBlindsModel windowBlindsModel, BuilderDoorWithBlindsTargetActions actions, UnityCastTargetSubsystemChecker checker, PlotSlotModel plotSlotModel)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private void PrepareDoorAndBlindsTargetActions()
		{
		}

		private void PrepareDoorTargetActions()
		{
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
