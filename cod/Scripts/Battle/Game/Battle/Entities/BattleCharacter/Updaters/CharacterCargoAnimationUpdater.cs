using Core;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.CharacterCargo;
using Models.References.Cargo;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterCargoAnimationUpdater : LODUpdater
	{
		private readonly CharacterCargoModel _cargoModel;

		private readonly CharacterAnimationView _view;

		private CargoDescription _cargo;

		public CharacterCargoAnimationUpdater(CharacterCargoModel cargoModel, CharacterAnimationView view, IRegisterDisposable registerDisposable)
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
