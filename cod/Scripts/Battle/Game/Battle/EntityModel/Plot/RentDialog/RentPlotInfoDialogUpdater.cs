using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Game.Global.Inventory;
using Game.Global.Models;
using Game.Global.UI;

namespace Game.Battle.EntityModel.Plot.RentDialog
{
	public class RentPlotInfoDialogUpdater : IUpdater
	{
		private readonly RentPlotInfoDialogView _dialogView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly RegionUserModel _regionUserModel;

		private readonly INow _now;

		private readonly bool _hasRequiredItem;

		private readonly bool _isLocalMove;

		public RentPlotInfoDialogUpdater(GlobalModel globalModel, BattleModel battleModel, RentPlotInfoDialogView dialogView, IBattleEntitiesModel battleEntitiesModel, GlobalScreenContent globalScreenContent, PointerButtonsItemModel itemsForTooltipModel, InventoryItemViewDescriptions inventoryItemViewDescriptions)
		{
		}

		public void Update()
		{
		}
	}
}
