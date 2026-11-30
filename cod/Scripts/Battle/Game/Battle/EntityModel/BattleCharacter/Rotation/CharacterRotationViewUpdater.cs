using Core.Updater;
using Game.Global.Character;
using Models.Models.BattleCharacterStateModel;

namespace Game.Battle.EntityModel.BattleCharacter.Rotation
{
	public class CharacterRotationViewUpdater : IUpdater
	{
		private readonly CharacterMovementView _movementView;

		private readonly CharacterRotationModel _rotationModel;

		private readonly IBattleCharacterStateModel _stateModel;

		public CharacterRotationViewUpdater(CharacterMovementView view, CharacterRotationModel rotationModel, IBattleCharacterStateModel stateModel)
		{
		}

		public void Update()
		{
		}
	}
}
