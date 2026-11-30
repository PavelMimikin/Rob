using System;
using Core.Pool;
using Core.Updater;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;
using UI;

namespace Game.Battle.Inventory.Cost
{
	public class InventoryCostViewUpdater : UpdaterPoolItem, IUpdater
	{
		private struct SlotSnapshot
		{
			public InventoryItemDescription Item;

			public int Stack;

			public int Ammo;

			public int Durability;

			public bool Revealed;

			public int Cost;
		}

		private IInventoryModel _inventoryModel;

		private TextLabel<Money> _totalCostView;

		private IRevealContainerModel _revealContainerModel;

		private Func<bool> _getIsVisible;

		private bool _isVisible;

		private SlotSnapshot[] _slotSnapshots;

		private int _totalCost;

		public InventoryCostViewUpdater Init(IInventoryModel inventoryModel, TextLabel<Money> totalCostView, IRevealContainerModel revealContainerModel, Func<bool> getIsVisible)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void InitSnapshots()
		{
		}

		private bool RefreshSnapshots()
		{
			return false;
		}

		private SlotSnapshot BuildSnapshot(IInventorySlotModel slot)
		{
			return default(SlotSnapshot);
		}

		void IUpdater.Update()
		{
		}
	}
}
