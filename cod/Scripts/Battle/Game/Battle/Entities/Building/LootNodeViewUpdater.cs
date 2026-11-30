using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BattleScreenContentModels;
using Game.Global.SoundEmit;
using Game.Locations;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.LootNode;

namespace Game.Battle.Entities.Building
{
	public class LootNodeViewUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public LootNodeViewUpdater Init(LootNodeModel lootNodeModel, LootNodeViewDescriptions viewDescriptions, LootNodeView view, SoundEmitter soundEmitter, HintTipKeys hintTipKeys, UnavailableTargetActionsKeys unavailableKeys, NotificationError notificationError, PersonalNotificationModel notificationModel, BattleModel battleModel, ITargetSubsystem targetSubsystem, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, BattleScreenContent content)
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
