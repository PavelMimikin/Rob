using System.Collections.Generic;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Tutorial;
using Game.Targets;
using Models.References;

namespace Game.Battle.EntityModel.VehicleSpawner
{
	public class VehicleSpawnerTargetProvider : TargetActionsProvider
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModeDescription _battleMode;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly VehicleSpawnerTargetActions _actions;

		private readonly LocalizationKeys _localizationKeys;

		public VehicleSpawnerTargetProvider(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, VehicleSpawnerTargetActions actions, LocalizationKeys localizationKeys)
		{
		}

		protected internal override void FillTargetActions(List<ITargetAction> actions)
		{
		}
	}
}
