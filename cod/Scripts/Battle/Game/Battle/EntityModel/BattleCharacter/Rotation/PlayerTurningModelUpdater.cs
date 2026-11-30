using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Player.Rotation;
using Game.Global.Character;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BattleStance;
using Models.Models.CharacterVelocity;
using Models.References.Character;

namespace Game.Battle.EntityModel.BattleCharacter.Rotation
{
	public class PlayerTurningModelUpdater : IUpdater
	{
		private const float _eps = 0.001f;

		private readonly CharacterRotationModel _rotationModel;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly PlayerTurningModel _turningModel;

		private readonly BattleStanceModel _battleStanceModel;

		private readonly CharacterVelocityModel _velocityModel;

		private readonly BattleCharacterSkeletonDeformationConfig _skeletonDeformationDescription;

		private readonly INow _now;

		public PlayerTurningModelUpdater(CharacterRotationModel rotationModel, IBattleCharacterStateModel stateModel, PlayerTurningModel turningModel, BattleStanceModel battleStanceModel, CharacterVelocityModel velocityModel, BattleCharacterSkeletonDeformationConfig skeletonDeformationDescription, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
