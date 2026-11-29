using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.BattlePass;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Game.UI;
using GameStates;
using Inputs;
using Models.References;
using Network.Connections;

namespace Game.MainMenu.SkinCenter;

public class TouchMainMenuSkinCenterDialogInputHandler : IInputHandler
{
	private readonly SkinCenterDialogModel _dialogModel;

	private readonly (InputMask, IUpdater)[] _handlers;

	private readonly (InputMask, IUpdater)[] _emptyHandlers;

	public (InputMask, IUpdater)[] Handlers => null;

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public TouchMainMenuSkinCenterDialogInputHandler(GlobalModel globalModel, SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, ConnectionState connectionState, ClickableItemsModel<SkinCenterTab> clickableTabsModel, TouchSkinCenterDialogView view, InputActions inputActions, ClickableItemsModel<CryptoCoinsPackDescription> clickableCoinsPacksModel, GlobalScreenContent content, IRoomConnections roomConnections, SkinCenterModel skinCenterModel, SkinCenterShopPacksModel shopPacksModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassPurchaseRules battlePassPurchaseRules)
	{
	}
}
