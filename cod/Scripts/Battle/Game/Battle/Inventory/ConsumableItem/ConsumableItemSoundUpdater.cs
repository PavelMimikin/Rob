using Core.Updater;
using Game.Global.Inventory;
using UnityEngine;

namespace Game.Battle.Inventory.ConsumableItem
{
	public class ConsumableItemSoundUpdater : IUpdater
	{
		private readonly ConsumableItemSoundModel _soundModel;

		private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private readonly GameObject _soundEmitter;

		public ConsumableItemSoundUpdater(ConsumableItemSoundModel soundModel, InventoryItemViewDescriptions inventoryItemViewDescriptions, GameObject soundEmitter)
		{
		}

		public void Update()
		{
		}
	}
}
