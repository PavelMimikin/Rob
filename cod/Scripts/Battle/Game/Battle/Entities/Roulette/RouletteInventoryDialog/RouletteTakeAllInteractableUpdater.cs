using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Models.Models.InventoryModel;
using Models.Models.Roulette;

namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog
{
	public class RouletteTakeAllInteractableUpdater : UpdaterPoolItem, IUpdater
	{
		private CharacterRouletteRewardModel _rouletteRewardModel;

		private IInventoryModel _playerInventory;

		private ChangedSlotsInventoryModel _rouletteChangedSlotsInventoryModel;

		private ChangedSlotsInventoryModel _playerChangedSlotsInventoryModel;

		private ITakeAllView _view;

		public RouletteTakeAllInteractableUpdater Init(CharacterRouletteRewardModel rouletteRewardModel, IInventoryModel playerInventory, ChangedSlotsInventoryModel rouletteChangedSlotsInventoryModel, ChangedSlotsInventoryModel playerChangedSlotsInventoryModel, ITakeAllView view)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		public static bool CanTakeReward(CharacterRouletteRewardModel rouletteRewardModel, IInventoryModel playerInventory)
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}
