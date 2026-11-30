using AK.Wwise;
using Core;
using Core.Updater;
using Models.Models.BattleCharacter;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class BecomeCopPlayerSoundUpdater : IUpdater
	{
		private readonly BattleCharacterModel _serverModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _becomeCopEvent;

		private bool _wasCop;

		public BecomeCopPlayerSoundUpdater(BattleCharacterModel serverModel, GameObject soundEmitter, Event becomeCopEvent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
