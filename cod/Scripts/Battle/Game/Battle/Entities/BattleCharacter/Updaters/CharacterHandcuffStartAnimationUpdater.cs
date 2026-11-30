using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.ArrestTarget;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterHandcuffStartAnimationUpdater : IUpdater
	{
		private readonly ArrestTargetModel _arrestModel;

		private readonly CharacterAnimationView _animationView;

		private bool _isActive;

		public CharacterHandcuffStartAnimationUpdater(ArrestTargetModel arrestModel, CharacterAnimationView animationView)
		{
		}

		public void Update()
		{
		}
	}
}
