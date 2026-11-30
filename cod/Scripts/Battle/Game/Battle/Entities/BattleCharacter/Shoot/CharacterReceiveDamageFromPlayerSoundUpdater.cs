using AK.Wwise;
using Core.Updater;
using Models.Models.PrimitiveModel;
using Models.References.Battle;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Shoot
{
	public class CharacterReceiveDamageFromPlayerSoundUpdater : IUpdater
	{
		private readonly CharacterReceiveDamageFromPlayerModel _receiveDamageFromPlayerModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _extendBattleMode;

		private readonly IPrimitiveModel<PlayerRoleDescription> _serverModelRole;

		private long _lastIndex;

		public CharacterReceiveDamageFromPlayerSoundUpdater(CharacterReceiveDamageFromPlayerModel receiveDamageFromPlayerModel, GameObject soundEmitter, Event extendBattleMode, IPrimitiveModel<PlayerRoleDescription> serverModelRole)
		{
		}

		public void Update()
		{
		}
	}
}
