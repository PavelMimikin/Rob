using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Global.Character;
using Models.Models.SkeletonAnimation;

namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl
{
	public class CharacterHeadManualControlViewUpdater : IUpdater
	{
		private readonly SkeletonAnimationModel _skeletonAnimationModel;

		private readonly CharacterRelativeVelocityModel _relativeVelocityModel;

		private readonly CharacterRotationModel _rotationModel;

		private readonly CharacterHeadManualControlView _controlView;

		private float _deformationWeight;

		public CharacterHeadManualControlViewUpdater(SkeletonAnimationModel skeletonAnimationModel, CharacterRelativeVelocityModel relativeVelocityModel, CharacterRotationModel rotationModel, CharacterHeadManualControlRulesModel characterHeadManualControlRulesModel, CharacterAnimationView characterAnimationView)
		{
		}

		public void Update()
		{
		}
	}
}
