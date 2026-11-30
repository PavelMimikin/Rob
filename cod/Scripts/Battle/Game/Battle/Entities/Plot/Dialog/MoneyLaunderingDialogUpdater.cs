using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Plot;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Models.Models.InteractRaycast;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.Entities.Plot.Dialog
{
	public class MoneyLaunderingDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private PlayerEntityModel _player;

		private PlotEntityModel _plotEntityModel;

		private IDisposableContent<MoneyLaunderingDialogView> _content;

		public MoneyLaunderingDialogUpdater Init(CurrentInventoryModel.MoneyWorkbench currentInventoryModel, List<IUpdater> mainInputUpdaters, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, Transform canvasParent, BattleModel battleModel, GlobalModel globalModel, IRoomConnection battleRoomConnection, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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
