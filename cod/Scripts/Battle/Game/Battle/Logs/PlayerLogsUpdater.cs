using Core.Updater;
using Models.Models.BattleCharacterStateModel;
using Models.Models.ItemInHands;
using Models.References.Battle;
using Models.References.Inventory;

namespace Game.Battle.Logs
{
	public class PlayerLogsUpdater : IUpdater
	{
		private const string _sentryStateKey = "game.battle.state";

		private const string _sentryRoleKey = "game.battle.role";

		private const string _sentryItemKey = "game.battle.item";

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private BattleCharacterState? _state;

		private PlayerRoleDescription _role;

		private InventoryItemDescription _item;

		public PlayerLogsUpdater(IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateState(BattleCharacterState state)
		{
		}

		private void UpdateRole(PlayerRoleDescription role)
		{
		}

		private void UpdateItemInHands(ItemInHandsModel itemInHandsModel)
		{
		}
	}
}
