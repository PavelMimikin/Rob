using AK.Wwise;
using Core;
using Models.Models.ProlongedInteraction;
using UnityEngine;

namespace Game.Battle.EntityModel.Building.StaticLootObject
{
	public class CharacterRefillEquipSoundUpdater : LODUpdater
	{
		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private readonly Event _refillEquipEvent;

		private readonly GameObject _soundEmitter;

		private bool _isActive;

		public CharacterRefillEquipSoundUpdater(ProlongedInteractionModel prolongedInteractionModel, IRegisterDisposable registerDisposable, Event refillEquipEvent, GameObject soundEmitter)
		{
		}

		private void Dispose()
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
	}
}
