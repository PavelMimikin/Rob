using AK.Wwise;
using Core;
using Core.Updater;
using Game.Battle.Equipment.UsableItem;
using Game.Battle.Inventory.Progress;
using Models.Models.InventoryUseItem;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class UseItemInventorySoundUpdater : IUpdater
	{
		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly InventoryProgressItemModel _inventoryProgressItemModel;

		private readonly UsableItemViewDescriptions _usableItemViewDescriptions;

		private readonly InventoryUseItemModel _inventoryUseItemModel;

		private bool _isUsing;

		private long _useTs;

		public UseItemInventorySoundUpdater(GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable, InventoryProgressItemModel inventoryProgressItemModel, UsableItemViewDescriptions usableItemViewDescriptions, InventoryUseItemModel inventoryUseItemModel)
		{
		}

		public void Update()
		{
		}
	}
}
