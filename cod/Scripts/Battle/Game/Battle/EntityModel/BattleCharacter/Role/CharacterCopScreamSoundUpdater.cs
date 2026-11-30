using AK.Wwise;
using Core;
using Framework.Core.Now;
using Models.Models.BattleCharacter;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Role
{
	public class CharacterCopScreamSoundUpdater : LODUpdater
	{
		private readonly BattleCharacterModel _serverModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly INow _now;

		private bool _isActive;

		public CharacterCopScreamSoundUpdater(BattleCharacterModel serverModel, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable, INow now)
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
