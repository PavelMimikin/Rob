using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Models.Models.InventoryModel;

namespace Game.Battle.Buyer
{
	public class BuyerInfoUpdater : UpdaterPoolItem, IUpdater
	{
		private BuyerDialogUpdaterView _view;

		private BattleModel _battleModel;

		private PlayerEntityModel _player;

		private IInventoryModel _inventoryModel;

		private BuyerDialogModel _buyerDialogModel;

		private int _prevPotencialLevelIndex;

		public BuyerInfoUpdater Init(BuyerDialogUpdaterView view, BattleModel battleModel, PlayerEntityModel player, IInventoryModel inventoryModel, BuyerDialogModel buyerDialogModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void CalculateCash(out int cash, out int bonusCash, out int finalCash, out int bonusPercent, out float progressLevel, out int potencialLevelIndex)
		{
			cash = default(int);
			bonusCash = default(int);
			finalCash = default(int);
			bonusPercent = default(int);
			progressLevel = default(float);
			potencialLevelIndex = default(int);
		}

		private void UpdateView(int cash, int bonusPercent, int bonusCash, int finalCash, float progressLevel, int potencialLevelIndex)
		{
		}

		private bool IsSectorCenter()
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}
