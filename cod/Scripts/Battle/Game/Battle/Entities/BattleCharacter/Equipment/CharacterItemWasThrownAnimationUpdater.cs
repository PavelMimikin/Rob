using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.ItemActionProcess;

namespace Game.Battle.Entities.BattleCharacter.Equipment
{
	public class CharacterItemWasThrownAnimationUpdater : LODUpdater
	{
		private readonly ItemActionProcessModel _itemActionProcess;

		private readonly CharacterAnimationView _animationView;

		private int _state;

		public CharacterItemWasThrownAnimationUpdater(ItemActionProcessModel itemActionProcess, CharacterAnimationView animationView)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
