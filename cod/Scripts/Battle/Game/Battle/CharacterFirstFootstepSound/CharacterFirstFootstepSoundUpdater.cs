using AK.Wwise;
using Game.Battle.EntityModel.BattleCharacter.SoundHandling;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockdown;
using UnityEngine;

namespace Game.Battle.CharacterFirstFootstepSound
{
	public class CharacterFirstFootstepSoundUpdater : LODUpdater
	{
		private readonly CharacterFirstFootstepSoundModel _characterFirstFootstepSoundModel;

		private readonly IBattleCharacterStateModel _battleCharacterStateModel;

		private readonly KnockdownModel _knockdownModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _footstepEvent;

		private bool _isPlaying;

		public CharacterFirstFootstepSoundUpdater(CharacterFirstFootstepSoundModel characterFirstFootstepSoundModel, BattleCharacterModel battleCharacterModel, CharacterFootstepsEventView characterFootstepsEventView)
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
	}
}
