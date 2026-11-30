using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.SoundHandling;
using Models.Models.BattleCharacter;
using Models.References.Character;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Animations
{
	public class SelectAnimationControllerUpdater : IUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly CharacterFootstepsEventView _footstepsEventView;

		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly AnimatorControllersPool _animatorControllersPool;

		private readonly AnimatorOverrideController _unarmedOverrideController;

		private BattleCharacterAnimatorLayerDescription _currentState;

		public SelectAnimationControllerUpdater(CharacterAnimationView animationView, CharacterFootstepsEventView footstepsEventView, BattleCharacterModel battleCharacterModel, AnimatorControllersPool animatorControllersPool, AnimatorOverrideController unarmedOverrideController)
		{
		}

		public void Update()
		{
		}

		private void UpdateState()
		{
		}

		private bool HasStartStopMovement(BattleCharacterAnimatorLayerDescription state)
		{
			return false;
		}

		private static int GetFootstepMovementSet(BattleCharacterAnimatorLayerDescription state)
		{
			return 0;
		}

		private int GetKeepStateLayersMask(BattleCharacterAnimatorLayerDescription state)
		{
			return 0;
		}

		private bool StartsCargoLift(BattleCharacterAnimatorLayerDescription state)
		{
			return false;
		}

		private static bool IsCargo(BattleCharacterAnimatorLayerDescription state)
		{
			return false;
		}

		private BattleCharacterAnimatorLayerDescription GetState()
		{
			return null;
		}
	}
}
