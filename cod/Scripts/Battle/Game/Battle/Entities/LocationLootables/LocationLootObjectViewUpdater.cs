using System.Collections.Generic;
using System.Numerics;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Locations;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.LootObjectModel.Static;
using Models.References.Input;

namespace Game.Battle.Entities.LocationLootables
{
	public class LocationLootObjectViewUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public LocationLootObjectViewUpdater Init(StaticLootObjectModel staticLootObjectModel, LocationScreenViewModel locationScreenViewModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, BattleModel battleModel, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, Vector3 lootObjectPosition, Quaternion lootObjectOrientation, UseEntityCommandDescription useEntityCommandDescription, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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
