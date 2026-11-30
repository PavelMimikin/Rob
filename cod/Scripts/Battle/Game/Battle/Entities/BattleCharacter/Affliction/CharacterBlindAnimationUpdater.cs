using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.PrimitiveModel;
using Models.References.Grenade.BlindedEffect;

namespace Game.Battle.Entities.BattleCharacter.Affliction
{
	public class CharacterBlindAnimationUpdater : LODUpdater
	{
		private readonly IPrimitiveModel<BlindedEffectDescription> _blindedEffectModel;

		private readonly CharacterAnimationView _animationView;

		private readonly CharacterUnderGasModel _underGas;

		public CharacterBlindAnimationUpdater(IPrimitiveModel<BlindedEffectDescription> blindedEffectModel, CharacterAnimationView animationView, CharacterUnderGasModel underGas)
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
