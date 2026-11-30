using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UserInited;
using GameStates;
using Inputs;
using Network.Connections;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.MainMenu.SkinCenter
{
	public class MainMenuSkinCenterDialogUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public MainMenuSkinCenterDialogUpdater(GlobalModel globalModel, MainMenuScreenContent mainMenuScreenContent, MainMenuGlobalModel mainMenuGlobalModel, SkinCenterShopPacksModel skinCenterShopPacksModel, GlobalScreenContent globalScreenContent, Transform dialogContainer, Transform topDialogContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, ConnectionState connectionState, IRoomConnections roomConnections, IInitedModel regionUserInitedModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private static LocalizedString GetCantBuyCryptoReason(bool isInRegion, SkinCenterLocalization localization)
		{
			return null;
		}
	}
}
