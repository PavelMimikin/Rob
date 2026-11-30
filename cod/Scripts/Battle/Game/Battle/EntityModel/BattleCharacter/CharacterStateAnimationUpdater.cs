using Core.Updater;
using Game.Battle.EntityModel.Player;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterStateAnimationUpdater : IUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly StateAnimationModel _stateAnimationModel;

		private CharacterAnimationView.State _state;

		public CharacterStateAnimationUpdater(CharacterAnimationView animationView, StateAnimationModel stateAnimationModel)
		{
		}

		public void Update()
		{
		}
	}
}
