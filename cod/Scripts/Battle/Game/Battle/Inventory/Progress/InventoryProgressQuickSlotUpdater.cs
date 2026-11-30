using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Player;
using Models.Models.BattleCharacter;

namespace Game.Battle.Inventory.Progress
{
	public class InventoryProgressQuickSlotUpdater : IUpdater
	{
		private enum QuickSlotUseState
		{
			UsingFromQuickSlot = 0,
			SwitchToTargetSlot = 1,
			Using = 2
		}

		private readonly INow _now;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public InventoryProgressQuickSlotUpdater(INow now, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateProgress(PlayerEntityModel player)
		{
		}

		private static long SwitchToTargetSlotProgress(BattleCharacterModel characterModel, long now, long firstStep)
		{
			return 0L;
		}

		private static long UsingItemProgress(BattleCharacterModel characterModel, long now, long firstStep, long castDuration, long postCastDuration)
		{
			return 0L;
		}

		private static void UpdateSource(PlayerEntityModel player)
		{
		}

		private static void UpdateTarget(PlayerEntityModel player)
		{
		}

		private static QuickSlotUseState GetQuickSlotState(BattleCharacterModel characterModel)
		{
			return QuickSlotUseState.UsingFromQuickSlot;
		}
	}
}
