using AK.Wwise;
using Core;
using Models.Models.ProlongedInteraction;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class CharacterTakeCashSoundUpdater : LODUpdater
	{
		private readonly ProlongedInteractionModel _takeCashModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly Event _finishSoundEvent;

		private bool _isInProcess;

		public CharacterTakeCashSoundUpdater(ProlongedInteractionModel takeCashModel, GameObject soundEmitter, Event soundEvent, Event finishSoundEvent, IRegisterDisposable registerDisposable)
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

		private void StopSound()
		{
		}
	}
}
