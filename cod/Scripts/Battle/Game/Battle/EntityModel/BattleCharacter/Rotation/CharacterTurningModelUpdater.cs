using Core.Updater;
using Framework.Core.Now;
using Models.Models.Turning;
using Models.References.Character;

namespace Game.Battle.EntityModel.BattleCharacter.Rotation
{
	public class CharacterTurningModelUpdater : IUpdater
	{
		private readonly TurningModel _turningModel;

		private readonly CharacterTurningModel _characterTurningModel;

		private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationDescription;

		private readonly INow _now;

		public CharacterTurningModelUpdater(TurningModel turningModel, CharacterTurningModel characterTurningModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
