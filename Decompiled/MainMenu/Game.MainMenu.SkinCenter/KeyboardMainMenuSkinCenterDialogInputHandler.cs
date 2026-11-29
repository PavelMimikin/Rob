using Core;
using Core.Pool;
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

public class KeyboardMainMenuSkinCenterDialogInputHandler : IInputHandler
{
	private readonly SkinCenterDialogModel _dialogModel;

	private readonly (InputMask, IUpdater)[] _handlers;

	private readonly (InputMask, IUpdater)[] _emptyHandlers;

	public (InputMask, IUpdater)[] Handlers => null;

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public KeyboardMainMenuSkinCenterDialogInputHandler(GlobalModel globalModel, SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, ConnectionState connectionState, ClickableItemsModel<SkinCenterTab> clickableTabsModel, KeyboardSkinCenterDialogView view, InputActions inputActions, GlobalScreenContent content, IRoomConnections roomConnections, ClickableItemsModel<CryptoCoinsPackDescription> clickableCoinsPacksModel, SkinCenterModel skinCenterModel, SkinCenterShopPacksModel shopPacksModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassPurchaseRules battlePassPurchaseRules, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
	{
	}
}
