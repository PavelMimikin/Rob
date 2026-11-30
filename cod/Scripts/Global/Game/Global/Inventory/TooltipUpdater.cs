using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global.UI.Tooltip;
using Inputs;
using UnityEngine;

namespace Game.Global.Inventory
{
	public class TooltipUpdater : IUpdater
	{
		private readonly CompositeUpdater _updater;

		public TooltipUpdater(TooltipModel tooltipModel, GlobalModel globalModel, Transform dialogContainer, InventoryItemViewDescriptions inventoryItemViewDescriptions, InventoryItemTypeViewDescriptions inventoryItemTypeViewDescriptions, InputActions inputActions, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		private static IDisposableContent<ItemTooltipView> CreateTooltipContent(DeviceId deviceId, Transform dialogContainer, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		public void Update()
		{
		}
	}
}
