using Core.Updater;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Turning;

namespace Game.Battle.EntityModel.BattleCharacter.Rotation
{
	public class CharacterTurningAnimationUpdater : IUpdater
	{
		private readonly TurningModel _turningModel;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly CharacterTurningModel _characterTurningModel;

		private readonly CharacterAnimationView _animationView;

		private long _lastTurnTs;

		public CharacterTurningAnimationUpdater(TurningModel turningModel, IBattleCharacterStateModel stateModel, CharacterTurningModel characterTurningModel, CharacterAnimationView animationView)
		{
		}

		public void Update()
		{
		}
	}
}
