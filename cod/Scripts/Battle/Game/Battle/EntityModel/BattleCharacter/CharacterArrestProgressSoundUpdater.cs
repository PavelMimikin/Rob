using AK.Wwise;
using Core;
using Models.Models.ProlongedInteraction;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterArrestProgressSoundUpdater : LODUpdater
	{
		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private bool _isActive;

		public CharacterArrestProgressSoundUpdater(ProlongedInteractionModel prolongedInteractionModel, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable)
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
