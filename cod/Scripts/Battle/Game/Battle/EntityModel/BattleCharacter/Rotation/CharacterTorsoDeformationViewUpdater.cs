using System.Numerics;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Game.Global.Character;
using Models.Models.BattleStance;
using Models.Models.SkeletonAnimation;

namespace Game.Battle.EntityModel.BattleCharacter.Rotation
{
	public class CharacterTorsoDeformationViewUpdater : IUpdater
	{
		private readonly CharacterRotationModel _rotationModel;

		private readonly CharacterTorsoDeformationView _torsoDeformationView;

		private readonly CharacterCrouchModel _crouch;

		private readonly SkeletonAnimationModel _skeletonAnimationModel;

		private readonly BattleStanceModel _battleStanceModel;

		private Vector3 _deformation;

		private float _lastLookYaw;

		public CharacterTorsoDeformationViewUpdater(CharacterRotationModel rotationModel, CharacterTorsoDeformationView torsoDeformationView, CharacterCrouchModel crouch, SkeletonAnimationModel skeletonAnimationModel, BattleStanceModel battleStanceModel)
		{
		}

		public void Update()
		{
		}
	}
}
