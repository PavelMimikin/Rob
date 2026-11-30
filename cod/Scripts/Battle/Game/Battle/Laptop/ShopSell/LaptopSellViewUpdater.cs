using Core.Updater;
using Game.Battle.Inventory;
using UnityEngine;

namespace Game.Battle.Laptop.ShopSell
{
	public class LaptopSellViewUpdater : IUpdater
	{
		private readonly GameObject _sellDropAreaView;

		private readonly InventoryDragAndDropModel _dragAndDropModel;

		private bool? _isDropActive;

		public LaptopSellViewUpdater(GameObject sellDropAreaView, InventoryDragAndDropModel dragAndDropModel)
		{
		}

		public void Update()
		{
		}
	}
}
