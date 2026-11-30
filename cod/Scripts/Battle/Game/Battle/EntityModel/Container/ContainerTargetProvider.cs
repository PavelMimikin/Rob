using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.LocationEvents;
using Game.Battle.Target;
using Game.Targets;

namespace Game.Battle.EntityModel.Container
{
	public class ContainerTargetProvider : TargetProvider
	{
		private readonly ContainerEntityModel _entityModel;

		private readonly ContainerTargetActions _actions;

		private readonly HintTipKeys _hintTipKeys;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly LocationEventModel _locationEventModel;

		private readonly INow _time;

		private readonly UnityRaycastTargetOptions _targetOptions;

		public override bool IsUnlockContainerProviderCrutch
		{
			get
			{
				return false;
			}
		}

		public ContainerTargetProvider(ContainerEntityModel entityModel, ContainerTargetActions actions, HintTipKeys hintTipKeys, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys, LocationEventModel locationEventModel, INow time)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
