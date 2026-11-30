using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Game.Targets;

namespace Game.Battle.EntityModel.Loot
{
	public class LootEntityViewUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private ScopesLoadingModel _scopesLoadingModel;

		private CharacterBagViewDescription _bagViewDescription;

		private LootEntityView _lootEntityView;

		private bool _isCustomized;

		public LootEntityViewUpdater Init(LootEntityModel entityModel, LootEntityView lootEntityView, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, ITargetSubsystem targetSubsystem, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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
