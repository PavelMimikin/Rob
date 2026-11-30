using AK.Wwise;
using Core;
using Framework.Core.Now;
using Models.Models.ProlongedInteraction;
using Models.References;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class CharacterProlongedInteractionSoundUpdater : LODUpdater
	{
		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private readonly MutuallyExclusiveProcessesDescription _process;

		private readonly GameObject _soundEmitter;

		private readonly INow _now;

		private readonly Event _soundEvent;

		private readonly Event _finishSoundEvent;

		private bool _isInProcessCached;

		private long _endTs;

		public CharacterProlongedInteractionSoundUpdater(ProlongedInteractionModel prolongedInteractionModel, GameObject soundEmitter, Event soundEvent, Event finishSoundEvent, INow now, IRegisterDisposable registerDisposable, MutuallyExclusiveProcessesDescription process)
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

		private void StopCurrentEvent()
		{
		}
	}
}
