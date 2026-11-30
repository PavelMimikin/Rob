using Core.Updater;
using Framework.Core.Now;
using Models.Models.BattleCharacter;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.References.Character;
using UnityEngine;

namespace Game.Battle.CharacterFirstFootstepSound
{
	public class CharacterFirstFootstepSoundModelUpdater : IUpdater
	{
		private const float _distanceDelta = 0.001f;

		private readonly CharacterFirstFootstepSoundModel _characterFootstepSoundModel;

		private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState;

		private readonly IPositionModel _positionModel;

		private readonly long _firstFootstepCooldown;

		private readonly INow _serverNow;

		private Vector3 _oldPosition;

		private long _cooldownEndTs;

		private bool _isMoving;

		public CharacterFirstFootstepSoundModelUpdater(CharacterFirstFootstepSoundModel characterFootstepSoundModel, BattleCharacterModel battleCharacterModel, INow serverNow, long firstFootstepCooldown, IPositionModel positionModel)
		{
		}

		public void Update()
		{
		}

		private bool GetIsMoving(Vector3 position)
		{
			return false;
		}

		private void UpdatePlayerFirstFootstepSoundModel(bool isMoving, long now)
		{
		}
	}
}
