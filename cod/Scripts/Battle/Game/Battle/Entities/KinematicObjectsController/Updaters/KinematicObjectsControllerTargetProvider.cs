using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.KinematicObjectsController;
using Models.Models.PlotSlot;

namespace Game.Battle.Entities.KinematicObjectsController.Updaters
{
	public class KinematicObjectsControllerTargetProvider : TargetProvider
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly KinematicObjectsControllerModel _kinematicObjectsController;

		private readonly BattleModel _battleModel;

		private readonly INow _now;

		private readonly KinematicObjectsControllerTargetActions _actions;

		private readonly InteractAreasTargetSubsystem.Options _options;

		private readonly UnavailableTargetActionsKeys _unavailable;

		private readonly PlotSlotModel _plotSlotModel;

		public KinematicObjectsControllerTargetProvider(KinematicObjectsControllerModel kinematicObjectsController, BattleModel battleModel, KinematicObjectsControllerTargetActions actions, BattleScreenContent content, PlotSlotModel plotSlotModel)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
