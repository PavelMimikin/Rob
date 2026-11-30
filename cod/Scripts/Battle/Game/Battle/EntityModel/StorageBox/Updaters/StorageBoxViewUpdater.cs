using Core;
using Core.Updater;
using Game.Battle.EntityModel.StorageBox.Views;
using Game.Common;
using Game.Global;
using Game.Targets;
using Models.Models.StorageBox;

namespace Game.Battle.EntityModel.StorageBox.Updaters
{
	public class StorageBoxViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public StorageBoxViewUpdater(GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, StorageBoxModel storageBoxModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable, StorageBoxView view)
		{
		}

		public void Update()
		{
		}
	}
}
