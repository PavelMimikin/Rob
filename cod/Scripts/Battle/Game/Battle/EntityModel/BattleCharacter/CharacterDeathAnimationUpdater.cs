using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Models.Models.BattleCharacterStateModel;
using Models.Models.PrimitiveModel;
using Models.References.Character;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterDeathAnimationUpdater : IUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly CharacterWithWeaponAnimationView _withWeaponAnimationView;

		private readonly bool _isInstantDead;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState;

		private BattleCharacterState _state;

		public CharacterDeathAnimationUpdater(BattleCharacterEntityView view, bool isInstantDead, IBattleCharacterStateModel stateModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState)
		{
		}

		public void Update()
		{
		}
	}
}
