using AK.Wwise;
using Core;
using Core.Updater;
using Models.Models.ItemActionProcess;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Equipment
{
	public class ItemActionSoundUpdater : IUpdater
	{
		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly ItemActionProcessModel _itemActionProcessModel;

		private readonly Switch _itemTypeSwitch;

		private int _minSoundEvent;

		private bool _isInCast;

		public ItemActionSoundUpdater(ItemActionProcessModel itemActionProcessModel, Switch itemTypeSwitch, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void PlaySound()
		{
		}

		private void StopSound()
		{
		}
	}
}
