using Core.Updater;
using Models.Models.Crouch;

namespace Game.Battle.EntityModel.BattleCharacter.Location
{
	public class CharacterHiddenModelUpdater : IUpdater
	{
		private readonly IsHiddenModel _hidden;

		private readonly HidingInteractionView _interactionView;

		private readonly CrouchModel _crouchModel;

		public CharacterHiddenModelUpdater(IsHiddenModel hidden, HidingInteractionView interactionView, CrouchModel crouchModel)
		{
		}

		public void Update()
		{
		}
	}
}
