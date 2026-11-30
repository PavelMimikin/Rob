using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Targets;
using Models.Models.PhysicsScene;
using Models.Models.Plot;
using Models.Models.PlotSlot;
using Models.References.Builder;

namespace Game.Battle.EntityModel.Plot.Builder
{
	public class CompoundWallViewUpdater : IUpdater
	{
		private readonly PlotModel _plotModel;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly PlotSlotModel _plotSlotModel;

		private CompoundWallDescription _description;

		private IUpdater _updater;

		private IRegisterDisposable _registerDisposable;

		public CompoundWallViewUpdater(PlotEntityModel plotEntityModel, IRegisterDisposable plotRegisterDisposable, GlobalModel globalModel, BattleModel battleModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, PhysicsSceneModel physicsSceneModel, GlobalScreenContent globalScreenContent, PlotSlotModel plotSlotModel)
		{
		}

		public void Update()
		{
		}

		private bool TryCreate()
		{
			return false;
		}

		private void Dispose()
		{
		}
	}
}
