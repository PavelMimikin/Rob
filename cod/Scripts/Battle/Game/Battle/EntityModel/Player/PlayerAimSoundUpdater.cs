using AK.Wwise;
using ClientCore.Time;
using Core.Updater;
using Models.Models.AimState;
using Models.References;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerAimSoundUpdater : IUpdater
	{
		private const long AimSoundDelay = 500L;

		private readonly TimeModel _timeModel;

		private readonly AimStateModel _aimStateModel;

		private readonly Event _aimEnter;

		private readonly Event _aimExit;

		private readonly GameObject _soundEmitter;

		private long _oldTs;

		private AimStateDescription _oldState;

		public PlayerAimSoundUpdater(TimeModel timeModel, AimStateModel aimStateModel, GameObject soundEmitter, Event aimEnter, Event aimExit)
		{
		}

		public void Update()
		{
		}

		private void PlayAimSound()
		{
		}
	}
}
