using AK.Wwise;
using Core;
using Core.Updater;
using Models.Models.EquipSlotModel;
using Models.Models.EquipSlotsDelays;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class EquipmentSlotDelayLockSoundUpdater : IUpdater
	{
		private readonly IEquipSlotModel _slotModel;

		private readonly EquipSlotsDelaysModel _equipSlotsDelaysModel;

		private readonly GameObject _playerSoundView;

		private readonly Event _equipEvent;

		private readonly Event _unequipEvent;

		private InventoryItemDescription _itemDescription;

		private long _slotDelayEndTs;

		public EquipmentSlotDelayLockSoundUpdater(IEquipSlotModel slotModel, EquipSlotsDelaysModel equipSlotsDelaysModel, GameObject playerSoundView, Event equipEvent, Event unequipEvent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
