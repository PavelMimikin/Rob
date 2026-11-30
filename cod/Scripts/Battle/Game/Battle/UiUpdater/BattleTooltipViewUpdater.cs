using Core;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Game.Global.UI.Tooltip;
using UnityEngine.InputSystem;

namespace Game.Battle.UiUpdater
{
	public class BattleTooltipViewUpdater : BaseTooltipViewUpdater
	{
		private CargoTooltipContextAdapter _cargoContextAdapter;

		private InventoryTooltipContextAdapter _inventoryContextAdapter;

		private BattleSimpleInventoryTooltipContextAdapter _battleSimpleInventoryContextAdapter;

		private CarTooltipContextAdapter _carTooltipContextAdapter;

		private HelicopterTooltipContextAdapter _helicopterTooltipContextAdapter;

		private VendorTreeTooltipContextAdapter _vendorTreeTooltipContextAdapter;

		private VendorTreeImprisonmentLockedNodeTooltipContextAdapter _vendorTreeImprisonmentLockedNodeTooltipContextAdapter;

		private SimpleTooltipContextAdapter _simpleContextAdapter;

		private ITooltipContextAdapter _adapter;

		public BattleTooltipViewUpdater Init(GlobalModel globalModel, BattleModel battleModel, ItemTooltipView tooltipView, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, TooltipModel tooltipModel, InputAction splitInputAction, IRegisterDisposable registerDisposable, CurrentInventoryModel currentInventoryModel = null)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}
	}
}
