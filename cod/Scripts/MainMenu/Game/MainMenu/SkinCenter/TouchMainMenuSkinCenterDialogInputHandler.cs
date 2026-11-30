using System;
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

namespace Game.MainMenu.SkinCenter
{
	public class TouchMainMenuSkinCenterDialogInputHandler : IInputHandler
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly ValueTuple<InputMask, IUpdater>[] _handlers;

		private readonly ValueTuple<InputMask, IUpdater>[] _emptyHandlers;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			get
			{
				return null;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public TouchMainMenuSkinCenterDialogInputHandler(GlobalModel globalModel, SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, ConnectionState connectionState, ClickableItemsModel<SkinCenterTab> clickableTabsModel, TouchSkinCenterDialogView view, InputActions inputActions, ClickableItemsModel<CryptoCoinsPackDescription> clickableCoinsPacksModel, GlobalScreenContent content, IRoomConnections roomConnections, SkinCenterModel skinCenterModel, SkinCenterShopPacksModel shopPacksModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassPurchaseRules battlePassPurchaseRules)
		{
		}
	}
}
