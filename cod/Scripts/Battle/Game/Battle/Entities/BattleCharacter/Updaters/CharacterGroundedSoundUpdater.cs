using System.Collections.Generic;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.Player;
using Models.Models.BattleCharacter;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterGroundedSoundUpdater : LODUpdater
	{
		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly GameObject _soundEmitter;

		private readonly StateAnimationModel _stateAnimationModel;

		private readonly List<DistanceEvent> _groundedEvents;

		private float _fallDistance;

		private float _startPositionY;

		private bool _isActive;

		private CharacterAnimationView.State _state;

		public CharacterGroundedSoundUpdater(BattleCharacterModel battleCharacterModel, GameObject soundEmitter, StateAnimationModel stateAnimationModel, List<DistanceEvent> groundedEvents)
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

		private void PlaySound(float fallDistance)
		{
		}
	}
}
