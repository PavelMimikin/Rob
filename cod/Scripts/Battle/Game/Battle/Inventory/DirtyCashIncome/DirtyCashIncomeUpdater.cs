using System.Collections.Generic;
using Content.ContentWrappers;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.UI;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.Inventory.DirtyCashIncome
{
	public class DirtyCashIncomeUpdater : UpdaterPoolItem, IUpdater
	{
		private const long _maxTimePassToShow = 1000L;

		private DirtyCashIncomeModel _dirtyCashIncomeModel;

		private PooledLoadedComponentContent<ResourcePopupView> _resourcePopupViewPool;

		private IInventorySlotModel _inventorySlotModel;

		private RectTransform _parent;

		private Vector2 _spawnPosition;

		private INow _now;

		private readonly HashSet<IDisposableContent<ResourcePopupView>> _contents;

		private readonly List<IDisposableContent<ResourcePopupView>> _removed;

		public DirtyCashIncomeUpdater Init(BattleModel battleModel, InventoryScreenContent inventoryScreenContent, IInventorySlotModel inventorySlotModel, RectTransform parent, Vector2 itemPosition, float cellSize, InventoryItemCellsSize inventoryItemCellsSize)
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
