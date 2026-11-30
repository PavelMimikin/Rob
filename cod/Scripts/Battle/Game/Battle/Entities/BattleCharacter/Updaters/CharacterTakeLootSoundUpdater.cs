using Core;
using Game.Global.Inventory;
using Models.Models.LootObjectModel;
using Models.Models.ProlongedInteraction;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterTakeLootSoundUpdater : LODUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private readonly GameObject _soundEmitter;

		private readonly InventoryItemViewDescriptions _itemViewDescriptions;

		private readonly InventoryItemTypeViewDescriptions _itemTypeViewDescriptions;

		private long _ts;

		private int _entityId;

		public CharacterTakeLootSoundUpdater(IBattleEntitiesModel battleEntitiesModel, ProlongedInteractionModel prolongedInteractionModel, GameObject soundEmitter, InventoryItemViewDescriptions itemViewDescriptions, InventoryItemTypeViewDescriptions itemTypeViewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		protected override void InnerUpdate()
		{
		}

		private void PlayTakenItemSound(int entityId)
		{
		}

		private bool TryGetLootObject(int entityId, out ILootObjectModel lootObjectModel)
		{
			lootObjectModel = null;
			return false;
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
