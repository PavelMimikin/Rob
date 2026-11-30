using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global.Inventory.Reveal.Models;
using UnityEngine;

namespace Game.Battle.Inventory.Reveal
{
	public class InventoryCellsRevealUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private IRevealContainerModel _revealContainerModel;

		private InventoryRevealViewDescriptions _viewDescriptions;

		private GameObject _uiSoundObject;

		private bool _isActive;

		public InventoryCellsRevealUpdater Init(IRevealContainerModel revealContainerModel, List<IInventoryItemMoveContext> moveContexts, ScrolledCellsUiView view, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void StopSound()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
