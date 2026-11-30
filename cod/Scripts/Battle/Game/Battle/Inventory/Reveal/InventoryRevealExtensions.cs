using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Ui;
using Game.Common;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory.Reveal
{
	public static class InventoryRevealExtensions
	{
		public static bool IsRevealed(IInventorySlotModel slot, IRevealContainerModel revealContainerModel)
		{
			return false;
		}

		public static bool IsRevealed(InventorySlotDescription slot, IRevealContainerModel revealContainerModel)
		{
			return false;
		}

		public static bool HasRevealedSlots(BusySlotsModel busySlotsModel, IRevealContainerModel revealContainerModel)
		{
			return false;
		}

		public static void TryAddInventoryRevealUpdaters(List<IUpdater> updaters, IRevealContainerModel revealContainerModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, List<IInventoryItemMoveContext> itemMoveContexts, ExternalInventoryDialogView uiView, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public static IRevealContainerModel GetRevealModel(this InventoryRevealModel model, IInventoryModel inventoryModel, InventoryRevealIdModel revealIdModel)
		{
			return null;
		}
	}
}
