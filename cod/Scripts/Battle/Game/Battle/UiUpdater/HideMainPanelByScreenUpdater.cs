using Core.Updater;
using Game.Battle.Achievement;
using Game.Battle.Entities.Building;
using Game.Battle.EntityModel.Roulette.RouletteDialog;
using Game.Battle.Inventory;
using Game.Battle.Laptop;
using Game.Battle.Map;
using Game.Battle.PopUpPresentationDialog;
using Game.Battle.Ui;
using Game.Battle.Ui.Aim.Sights;
using Game.Battle.VendorTree.Models;
using Game.Global;
using Game.Global.Codex;
using Game.Global.LandOwnership;
using Game.Global.Reputation;
using Game.Global.Tattoo.Dialog;
using Game.Global.UI.SkinCenter;
using Game.Global.Ui.SideMenu.Dialog;
using Game.Shared.Models.Screens;

namespace Game.Battle.UiUpdater
{
	public class HideMainPanelByScreenUpdater : IUpdater
	{
		private enum ScreenStatesGroup
		{
			none = -1,
			closed = 0,
			inventory_opened = 1,
			side_menu_opened = 2
		}

		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly AimPointerView _aimPointerView;

		private readonly AimSightsUiView _aimSightsUiView;

		private readonly MapDialogModel _mapDialogModel;

		private readonly ReputationDialogModel _reputationDialogModel;

		private readonly PopUpPresentationDialogModel _popUpPresentationDialogModel;

		private readonly IBattleUiView _battleUiView;

		private readonly ITopBattleUIView _topBattleUIView;

		private readonly BattleScreenView _battleScreenView;

		private readonly RouletteDialogModel _rouletteDialogModel;

		private readonly CodexDialogModel _codexDialogModel;

		private readonly CopEquipDialogModel _copEquipDialogModel;

		private readonly VendorTreeDialogModel _vendorTreeDialogModel;

		private readonly LaptopDialogModel _laptopDialogModel;

		private readonly LandOwnershipDialogModel _landOwnershipDialogModel;

		private readonly AchievementsDialogModel _achievementsDialogModel;

		private readonly ScreenModel _sideMenuDialogScreenModel;

		private readonly SkinCenterDialogModel _skinCenterDialogModel;

		private readonly TattooUnlockDialogModel _tattooUnlockDialogModel;

		private ScreenStatesGroup _oldState;

		private bool _isFullScreen;

		public HideMainPanelByScreenUpdater(AimPointerView aimPointerView, AimSightsUiView aimSightsUiView, IBattleUiView battleUiView, ITopBattleUIView topBattleUIView, BattleModel battleModel, GlobalModel globalModel, BattleScreenView battleScreenView, SideMenuDialogScreenModel sideMenuScreenScreenModel)
		{
		}

		public void Update()
		{
		}

		private ScreenStatesGroup GetNewState()
		{
			return ScreenStatesGroup.closed;
		}

		private bool IsOpened(ScreenModel screenModel)
		{
			return false;
		}
	}
}
