using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Loot;
using Game.Battle.Target;
using Game.Locations;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.HideObject
{
	public class HideObjectTargetProvider : TargetProvider
	{
		private readonly HideObjectView _view;

		private readonly UnityRaycastTargetOptions _targetOptions;

		private readonly HideObjectTargetActions _targetActions;

		private readonly UnavailableTargetActionsKeys _unavailable;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public HideObjectTargetProvider(HideObjectTargetActions targetActions, BattleScreenContent content, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private LocalizedString GetInvalidNotification()
		{
			return null;
		}
	}
}
