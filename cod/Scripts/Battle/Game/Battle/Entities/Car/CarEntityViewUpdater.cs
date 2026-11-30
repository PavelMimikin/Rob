using Core;
using Core.Updater;
using Game.Battle.EntityModel.Car;
using Game.Common;
using Game.Global;
using Game.Targets;
using Unity.Profiling;
using Utils.LightProbesManager;

namespace Game.Battle.Entities.Car
{
	public class CarEntityViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly ProfilerMarker _marker;

		public CarEntityViewUpdater(CarEntityModel entityModel, CarEntityView view, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, LightProbesManager lightProbesManager, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
