using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Shared.Models;
using Models.Models.InteractRaycast;
using UnityEngine;

namespace Game.Battle.Trunk
{
	public class TrunkDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public TrunkDialogUpdater Init(CurrentInventoryModel.Trunk currentInventoryModel, GlobalModel globalModel, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, BattleModel battleModel, InputActions.BattleActions actions, GlobalUISoundModel uiSoundModel, PersonalNotificationModel notificationModel, PlayerEntityModel player, Camera uiCamera, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void SetHeader(int id, string ownerClanTag, string ownerNickname, TrunkDialogView trunkDialogView, IBattleEntitiesModel battleEntitiesModel, CarSkinViewDescriptions carSkinViewDescriptions)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
