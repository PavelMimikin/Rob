using AK.Wwise;
using Core;
using Models.Models.CopInfo;
using Models.Models.ProlongedInteraction;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Role.Updaters
{
	public class CharacterArrestBagSoundUpdater : LODUpdater
	{
		private readonly CopInfoModel _copInfoModel;

		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly Event _prolongedSoundEvent;

		private int _trigger;

		private bool _isProcessActive;

		public CharacterArrestBagSoundUpdater(CopInfoModel copInfoModel, ProlongedInteractionModel prolongedInteractionModel, GameObject soundEmitter, Event soundEvent, Event prolongedSoundEvent, IRegisterDisposable registerDisposable)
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

		private void StopSounds()
		{
		}
	}
}
