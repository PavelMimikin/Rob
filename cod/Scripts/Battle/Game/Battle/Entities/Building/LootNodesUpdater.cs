using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global.SoundEmit;
using Game.Locations;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.LootNodes;
using Models.References.Building;

namespace Game.Battle.Entities.Building
{
	public class LootNodesUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public LootNodesUpdater Init(LocationBuildingDescription locationBuildingDescription, LootNodesModel lootNodes, LocationScreenViewModel locationScreenViewModel, SoundEmitter soundEmitter, LocalizationKeys keys, BattleModel battleModel, PersonalNotificationModel notificationModel, ITargetSubsystem targetSubsystem, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, BattleScreenContent content)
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
