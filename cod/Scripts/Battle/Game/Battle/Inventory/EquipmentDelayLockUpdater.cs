using Core;
using Core.Updater;
using Models.Models.BattleCharacter;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class EquipmentDelayLockUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public EquipmentDelayLockUpdater(BattleCharacterModel serverModel, EquipSlotSoundsViewDescriptions slotSoundsViewDescriptions, GameObject playerSoundView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
