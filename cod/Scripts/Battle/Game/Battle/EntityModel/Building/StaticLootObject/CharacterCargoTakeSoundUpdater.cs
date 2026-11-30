using AK.Wwise;
using Core;
using Models.Models.CharacterCargo;
using Models.Models.ProlongedInteraction;
using UnityEngine;

namespace Game.Battle.EntityModel.Building.StaticLootObject
{
	public class CharacterCargoTakeSoundUpdater : LODUpdater
	{
		private readonly ProlongedInteractionModel _takeCargoModel;

		private readonly CharacterCargoModel _characterCargoModel;

		private readonly Event _takeEvent;

		private readonly Event _trunkTakeEvent;

		private readonly GameObject _soundEmitter;

		private bool _isActive;

		private bool _hasCargo;

		public CharacterCargoTakeSoundUpdater(ProlongedInteractionModel prolongedInteractionModel, CharacterCargoModel characterCargoModel, IRegisterDisposable registerDisposable, Event takeEvent, Event trunkTakeEvent, GameObject soundEmitter)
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
