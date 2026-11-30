using AK.Wwise;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Models.References.Character;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerBulletsWhistleUpdater : IUpdater
	{
		private const float _radius = 1f;

		private readonly CharactersShotsModel _charactersShotsModel;

		private readonly IMovementModel _movementModel;

		private readonly CharacterCrouchModel _crouchModel;

		private readonly BattleCharacterConfig _config;

		private readonly Event _bulletWhistle;

		private readonly GameObject _soundEmitter;

		private long _tickIndex;

		public PlayerBulletsWhistleUpdater(CharactersShotsModel charactersShotsModel, IMovementModel movementModel, CharacterCrouchModel crouchModel, BattleCharacterConfig config, GameObject soundEmitter, Event bulletWhistle)
		{
		}

		public void Update()
		{
		}
	}
}
