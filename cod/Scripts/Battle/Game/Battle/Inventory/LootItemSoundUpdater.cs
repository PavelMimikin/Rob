using System.Collections.Generic;
using AK.Wwise;
using Core.Updater;
using Game.Battle.Sounds;
using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class LootItemSoundUpdater : IUpdater
	{
		private readonly LootItemSoundModel _lootItemSoundModel;

		private readonly InventoryItemViewDescriptions _itemViewDescriptions;

		private readonly InventoryItemTypeViewDescriptions _itemTypeViewDescriptions;

		private readonly BattleUISoundsViewDescription _soundsViewDescription;

		private readonly GameObject _playerEmitter;

		private readonly GameObject _uiEmitter;

		private readonly Event _findRareLoot;

		public LootItemSoundUpdater(LootItemSoundModel lootItemSoundModel, InventoryItemViewDescriptions itemViewDescriptions, InventoryItemTypeViewDescriptions itemTypeViewDescriptions, BattleUISoundsViewDescription soundsViewDescription, GameObject playerEmitter, GameObject uiEmitter, Event findRareLoot)
		{
		}

		public void Update()
		{
		}

		private Event GetDropEvent(IReadOnlyList<InventoryItemDescription> dropItems)
		{
			return null;
		}

		private int GetDropSoundPriority(InventoryItemDescription itemDescription)
		{
			return 0;
		}
	}
}
