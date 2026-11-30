using Core.Updater;
using Models.Models.BattleCharacterStateModel;

namespace Game.Battle.EntityModel.BattleCharacter.Weapon
{
	public class CharacterRenderersVisibleViewUpdater : IUpdater
	{
		private readonly CharacterClientModel _client;

		private readonly RendersVisibleView _view;

		private readonly IBattleCharacterStateModel _stateModel;

		private RendersVisibleView.Mode _state;

		public CharacterRenderersVisibleViewUpdater(CharacterClientModel client, RendersVisibleView view, IBattleCharacterStateModel stateModel)
		{
		}

		public void Update()
		{
		}
	}
}
