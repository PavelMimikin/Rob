using Core.Updater;
using Game.Global.Character;
using IK;
using Models.Models.Armed;
using Models.Models.BattleStance;
using Models.References.Character;

namespace Game.Battle.Entities.BattleCharacter.Rotation
{
	public class CharacterAimBlendArgsUpdater : IUpdater
	{
		private const float _changeSpeed = 5f;

		private readonly BlendArgs _blendArgs;

		private readonly CharacterRotationModel _rotationModel;

		private readonly ArmedModel _armed;

		private readonly BattleStanceModel _battleStance;

		private readonly float _pitchAbsBorder;

		private readonly float _yawAbsBorder;

		public CharacterAimBlendArgsUpdater(BlendArgs blendArgs, CharacterRotationModel rotationModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription, ArmedModel armed, BattleStanceModel battleStance)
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

		private void DiscardPitch()
		{
		}
	}
}
