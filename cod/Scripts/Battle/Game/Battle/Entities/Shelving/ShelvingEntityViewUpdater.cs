using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Targets;
using Models.Models.Shelving;

namespace Game.Battle.Entities.Shelving
{
	public class ShelvingEntityViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public ShelvingEntityViewUpdater(ShelvingModel shelvingModel, BattleModel battleModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, ShelvingEntityView view, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
