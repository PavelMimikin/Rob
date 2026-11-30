using Core.Updater;
using Game.Global.Character;
using Models.Models.BattleStance;
using Models.References.Character;

namespace Game.Battle.Entities.BattleCharacter.Rotation
{
	public class CharacterBoxingYawModelUpdater : IUpdater
	{
		private readonly CharacterRotationModel _rotationModel;

		private readonly BattleStanceModel _battleStance;

		private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationDescription;

		public CharacterBoxingYawModelUpdater(CharacterRotationModel rotationModel, BattleStanceModel battleStance, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription)
		{
		}

		public void Update()
		{
		}
	}
}
