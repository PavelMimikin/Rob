using Framework.Core.Collections;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.KinematicObjectsController;
using Models.Models.SafeDoor;

namespace Game.Battle.Entities.SafeDoor.ClosePanel
{
	public class SafeClosePanelTargetProvider : TargetProvider
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ReadOnly.Dictionary<int, KinematicObjectsControllerModel> _kinematicObjectsControllers;

		private readonly SafeDoorModel _safeDoorModel;

		private readonly SafeClosePanelTargetActions _actions;

		private readonly LocalizationKeys _localizationKeys;

		public SafeClosePanelTargetProvider(BattleModel battleModel, SafeDoorModel safeDoorModel, SafeClosePanelTargetActions actions, LocalizationKeys localizationKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
