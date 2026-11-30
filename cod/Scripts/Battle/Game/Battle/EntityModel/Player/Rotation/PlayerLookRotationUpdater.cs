using Core.Updater;
using Game.Global.Character;
using Models.Models.BattleStance;
using Models.References.Character;

namespace Game.Battle.EntityModel.Player.Rotation
{
	public class PlayerLookRotationUpdater : IUpdater
	{
		private readonly CharacterRotationModel _rotation;

		private readonly PlayerRotationInputModel _rotationInputModel;

		private readonly BattleStanceModel _battleStance;

		private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationDescription;

		public PlayerLookRotationUpdater(CharacterRotationModel rotation, PlayerRotationInputModel rotationInputModel, BattleStanceModel battleStance, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription)
		{
		}

		public void Update()
		{
		}
	}
}
