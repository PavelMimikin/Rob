using System;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global.BattlePass;
using Game.Global.Localization;
using Game.Global.Offers;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.UI;
using Inputs;
using Models.Models.ShopPacks;
using Models.References;
using Network.Connection;

namespace Game.Global.UI.SkinCenter
{
	public class KeyboardSkinCenterDialogInputHandler : IInputHandler
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly ValueTuple<InputMask, IUpdater>[] _handler;

		private readonly ValueTuple<InputMask, IUpdater>[] _emptyHandler;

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

		public KeyboardSkinCenterDialogInputHandler(GlobalModel globalModel, SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, ICoinsReadonlyModel coinsModel, ICoinsReadonlyModel cryptoCoinsModel, IRoomConnection connectionInputRules, IRoomConnection connectionCoinsInputRules, IRoomConnection connectionShopPacksInputRules, ClickableItemsModel<SkinCenterTab> clickableTabsModel, ClickableItemsModel<CryptoCoinsPackDescription> clickableCoinsPacksModel, KeyboardSkinCenterDialogView view, InputActions inputActions, GlobalLocalizationKeys localizationKeys, SkinCenterModel skinCenterModel, SkinCenterShopPacksModel shopPacksModel, ShopPackOwnershipModel shopPackOwnership, SkinCenterShopPacksViewDescriptions shopPacksViewDescriptions, CryptoCoinsPackViewDescriptions cryptoCoinsPackViewDescriptions, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassPurchaseRules battlePassPurchaseRules, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}
	}
}
