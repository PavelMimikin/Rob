using AK.Wwise;
using Core;
using Core.Updater;
using Game.Battle.Entities.Player.Bollard;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Role.Updaters
{
	public class BollardSoundUpdater : IUpdater
	{
		private readonly BollardActiveModel _bollardActiveModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _availableBollard;

		private readonly Event _unavailableBollard;

		public BollardSoundUpdater(BollardActiveModel bollardActiveModel, GameObject soundEmitter, Event availableBollard, Event unavailableBollard, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
