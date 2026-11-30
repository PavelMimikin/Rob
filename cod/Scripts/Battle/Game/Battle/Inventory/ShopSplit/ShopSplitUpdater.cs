using Core.Updater;
using Game.Battle.DirtyCash;
using Game.Battle.EntityModel.Player;
using Game.Battle.ShopSplit;
using Game.Common;
using Game.Global.ModalDialog;
using Models.Models.SettlementBonus;

namespace Game.Battle.Inventory.ShopSplit
{
	public class ShopSplitUpdater : IUpdater
	{
		private readonly DirtyCashModel _laptopDirtyCashModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly ShopSplitModel _splitModel;

		private readonly SettlementBonusModel _settlementBonusModel;

		private readonly TraderSplitSliderDialogRules _traderSplitSliderDialogRules;

		private readonly long _playerPublicId;

		private ShopSplitModel.Intentions _intention;

		public ShopSplitUpdater(ModalDialogModel modalDialogModel, ShopSplitModel shopSplitModel, PlayerEntityModel playerEntityModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, SettlementBonusModel settlementBonusModel, InputActions inputActions, DirtyCashModel laptopDirtyCashModel)
		{
		}

		public void Update()
		{
		}

		private int GetMaxCount()
		{
			return 0;
		}
	}
}
