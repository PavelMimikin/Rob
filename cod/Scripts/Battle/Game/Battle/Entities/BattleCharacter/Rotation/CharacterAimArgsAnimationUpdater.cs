using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Global.Character;
using Models.Models.Armed;
using Models.Models.BattleStance;
using Models.Models.BreakeColliderModel;
using Models.References.Character;

namespace Game.Battle.Entities.BattleCharacter.Rotation
{
	public class CharacterAimArgsAnimationUpdater : IUpdater
	{
		private const float _changeSpeed = 5f;

		private readonly CharacterRotationModel _rotationModel;

		private readonly CharacterAimingModel _aimingModel;

		private readonly ArmedModel _armed;

		private readonly BattleStanceModel _battleStance;

		private readonly BreakColliderModel _breakCollider;

		private readonly float _pitchAbsBorder;

		private readonly float _yawAbsBorder;

		public CharacterAimArgsAnimationUpdater(CharacterRotationModel rotationModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription, ArmedModel armed, BattleStanceModel battleStance, BreakColliderModel breakCollider, CharacterAimingModel aimingModel)
		{
		}

		public void Update()
		{
		}

		private void CalculateYaw()
		{
		}

		private void CalculatePitch()
		{
		}

		private void DiscardYaw()
		{
		}
	}
}
