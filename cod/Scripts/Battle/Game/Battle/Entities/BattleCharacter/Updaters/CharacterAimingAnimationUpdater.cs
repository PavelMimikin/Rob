using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterAimingAnimationUpdater : IUpdater
	{
		private readonly CharacterAimingModel _aimingModel;

		private readonly CharacterAnimationView _view;

		public CharacterAimingAnimationUpdater(CharacterAimingModel aimingModel, CharacterAnimationView view)
		{
		}

		public void Update()
		{
		}
	}
}
