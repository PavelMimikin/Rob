using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.References.Inventory;

namespace Game.Battle.Entities.BattleCharacter.Equipment
{
	public class CharacterThrowItemRenderersVisibleViewUpdater : LODUpdater
	{
		private readonly CharacterClientModel _client;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly ThrowItemViewModel _throwItemViewModel;

		private RendersVisibleView.Mode _state;

		private ThrowableItemDescription _throwableItem;

		public CharacterThrowItemRenderersVisibleViewUpdater(CharacterClientModel client, IBattleCharacterStateModel stateModel, ThrowItemViewModel throwItemViewModel)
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
