using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Game.Global.UI.Tooltip;
using Inputs;
using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class BattleTooltipUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private IDisposableContent<ItemTooltipView> _tooltipContent;

		private TooltipModel _tooltipModel;

		public BattleTooltipUpdater Init(TooltipModel tooltipModel, GlobalModel globalModel, BattleModel battleModel, Transform dialogContainer, InputActions inputActions, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, CurrentInventoryModel currentInventoryModel, IRegisterDisposable registerDisposable, IDisposableContent<ItemTooltipView> disposableTooltipContent = null)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private static IDisposableContent<ItemTooltipView> CreateTooltipContent(DeviceId deviceId, Transform dialogContainer, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		void IUpdater.Update()
		{
		}
	}
}
