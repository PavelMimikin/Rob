using System.Collections.Generic;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacterAnimator;
using Models.Models.CharacterHideObjectState;
using Models.Models.HitBoxAccessModel;
using Models.Models.PrimitiveModel;
using Models.References;
using Models.References.Character;

namespace Game.Battle.EntityModel.Player
{
	public class CharacterStateAnimationModelUpdater : IUpdater
	{
		private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState;

		private readonly ICharacterHiddenStateModel _hiddenStateModel;

		private readonly StateAnimationModel _stateAnimationModel;

		private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationConfig;

		private readonly BattleCharacterAnimatorModel _animatorModel;

		private readonly IHitBoxAccessModel _hitBoxAccessModel;

		private readonly BattleModeDescription _battleModeDescription;

		private readonly IPrimitiveModel<long> _timeFalling;

		private readonly HashSet<BattleCharacterAnimatorStateDescription> _fallingGroup;

		private readonly HashSet<BattleCharacterAnimatorStateDescription> _swimmingGroup;

		private readonly HashSet<BattleCharacterAnimatorStateDescription> _jumpingGroup;

		private CharacterControllerStateDescription _oldState;

		public CharacterStateAnimationModelUpdater(IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, ICharacterHiddenStateModel hiddenStateModel, StateAnimationModel stateAnimationModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationConfig, BattleCharacterAnimatorModel animatorModel, IHitBoxAccessModel hitBoxAccessModel, BattleModeDescription battleModeDescription, IPrimitiveModel<long> timeFalling)
		{
		}

		public void Update()
		{
		}

		private CharacterAnimationView.State GetControllerState()
		{
			return CharacterAnimationView.State.Grounded;
		}

		private CharacterAnimationView.State GetAnimatorState()
		{
			return CharacterAnimationView.State.Grounded;
		}
	}
}
