using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Emotion.Models;
using Game.Battle.SideMenu;
using Game.Battle.VendorTree.Models;
using Game.Common;
using Game.Global;
using Game.Global.Clan.ClanDialog;
using Game.Global.LandOwnership;
using Game.Global.Ui.SideMenu.Dialog;
using Game.Shared;
using Game.Shared.Models.Screens;
using Network.Connection;

namespace Game.Battle.Inputs
{
	public class BattleOpenInputDialogUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly InputModel _backInputModel;

		private readonly InputModel _useInputModel;

		private readonly InputModel _openInventoryInput;

		private readonly InputModel _openMapInput;

		private readonly SideMenuDialogScreenModel _sideMenuDialog;

		private readonly InputModel _openSideMenuDialogInput;

		private readonly InputModel _openEmotionDialogInput;

		private readonly InputModel _openClanBattleDialogInput;

		private readonly InputModel _openClanShowdownInputModel;

		private readonly EmotionDialogModel _emotionDialog;

		private readonly ScreenModel _clanBattleDialog;

		private readonly ClanDialogModel _clanDialogModel;

		private readonly LeaveFromBattleDialogRules _leaveFromBattleDialogRules;

		private readonly VendorTreeDialogModel _vendorTreeDialogModel;

		private readonly LandOwnershipDialogModel _landOwnershipDialogModel;

		private bool _isRequesting;

		public BattleOpenInputDialogUpdater(BattleModel battleModel, GlobalModel globalModel, NetworkStatusModel networkStatusModel, IRoomConnection roomConnection, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private bool IsAnyClanShowdownActive()
		{
			return false;
		}
	}
}
