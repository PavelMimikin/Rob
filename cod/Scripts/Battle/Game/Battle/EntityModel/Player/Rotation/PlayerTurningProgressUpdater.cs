using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.BattleCharacter.Rotation;
using Models.References.Character;

namespace Game.Battle.EntityModel.Player.Rotation
{
	public class PlayerTurningProgressUpdater : IUpdater
	{
		private readonly PlayerTurningModel _playerTurningModel;

		private readonly CharacterTurningModel _characterTurningModel;

		private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationDescription;

		private readonly INow _now;

		public PlayerTurningProgressUpdater(PlayerTurningModel playerTurningModel, CharacterTurningModel characterTurningModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
