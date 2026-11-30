using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Rotation;

namespace Game.Battle.EntityModel.Player.Rotation
{
	public class PlayerTurningAnimationUpdater : IUpdater
	{
		private readonly PlayerTurningModel _turningModel;

		private readonly CharacterTurningModel _characterTurningModel;

		private readonly CharacterAnimationView _animationView;

		private long _lastTurnTs;

		public PlayerTurningAnimationUpdater(PlayerTurningModel turningModel, CharacterTurningModel characterTurningModel, CharacterAnimationView animationView)
		{
		}

		public void Update()
		{
		}
	}
}
