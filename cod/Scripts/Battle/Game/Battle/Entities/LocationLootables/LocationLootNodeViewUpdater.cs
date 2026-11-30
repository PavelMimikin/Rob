using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Locations;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.LootNode;

namespace Game.Battle.Entities.LocationLootables
{
	public class LocationLootNodeViewUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public LocationLootNodeViewUpdater Init(LootNodeModel lootNodeModel, LootNodeView view, BattleScreenContent battleScreenContent, PersonalNotificationModel notificationModel, BattleModel battleModel, ITargetSubsystem targetSubsystem, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		public void Stop()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
