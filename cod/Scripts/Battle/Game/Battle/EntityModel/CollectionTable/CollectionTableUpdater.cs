using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global;
using Game.Targets;
using Models.Models.CollectionTableModel;
using Models.Models.CrouchStandUp;

namespace Game.Battle.EntityModel.CollectionTable
{
	public class CollectionTableUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public CollectionTableUpdater Init(ICollectionTableModel collectionModel, GlobalModel globalModel, BattleModel battleModel, CrouchStandUpModel crouchStandUpModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, CollectionTableView view, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
