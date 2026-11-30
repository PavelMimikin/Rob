using Game.Battle.Entities.BattleCharacter.MeleeAttack;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Models.Models.BattleCharacter;
using Models.Models.BreakeColliderModel;
using Models.Models.CustomizationModel;
using Models.Models.ItemActionProcess;
using Models.Models.MeleeAttack;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterSpineAdaptationViewUpdater : LODUpdater
	{
		private readonly SpineAdaptationManualBehavior _spineAdaptationManualBehavior;

		private readonly ItemActionProcessModel _itemActionProcess;

		private readonly MeleeAttackModel _meleeAttackModel;

		private readonly BreakColliderModel _breakColliderModel;

		private readonly CharacterCrouchModel _crouch;

		private readonly ICustomizationModel _customizationModel;

		private readonly SpineAdaptationViewDescription _spineAdaptationViewDescription;

		public CharacterSpineAdaptationViewUpdater(SpineAdaptationManualBehavior spineAdaptationManualBehavior, BattleCharacterModel character, CharacterClientModel client, SpineAdaptationViewDescription spineAdaptationViewDescription)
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
