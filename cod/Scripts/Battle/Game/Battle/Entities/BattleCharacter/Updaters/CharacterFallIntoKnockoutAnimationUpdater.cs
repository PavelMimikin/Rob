using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.Knockout;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterFallIntoKnockoutAnimationUpdater : IUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly KnockoutModel _knockout;

		private readonly INow _now;

		public CharacterFallIntoKnockoutAnimationUpdater(CharacterAnimationView animationView, KnockoutModel knockout, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
