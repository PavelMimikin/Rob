using Core.Updater;
using Game.Global.Character;
using Models.References.Character;

namespace Game.Battle.EntityModel.Player.Rotation
{
	public class PlayerRotationPitchUpdater : IUpdater
	{
		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly CharacterRotationModel _rotationModel;

		private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationDescription;

		public PlayerRotationPitchUpdater(PlayerRotationInputModel playerRotationInput, CharacterRotationModel rotationModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription)
		{
		}

		public void Update()
		{
		}
	}
}
