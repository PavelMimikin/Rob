using AK.Wwise;
using Core;
using Game.Battle.Entities.BattleCharacter.Equipment;
using Game.Battle.Equipment.ThrowableItem;
using Models.Models.ItemActionProcess;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Equipment
{
	public class CharacterThrowItemActionSoundUpdater : LODUpdater
	{
		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly ThrowItemViewModel _throwItemViewModel;

		private readonly ItemActionProcessModel _itemActionProcessModel;

		private readonly ThrowableItemViewDescriptions _throwableItemViewDescriptions;

		private int _minSoundEvent;

		private bool _isInCast;

		private ThrowableItemDescription _throwableItem;

		public CharacterThrowItemActionSoundUpdater(ItemActionProcessModel itemActionProcessModel, ThrowableItemViewDescriptions throwableItemViewDescriptions, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable, ThrowItemViewModel throwItemViewModel)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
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
