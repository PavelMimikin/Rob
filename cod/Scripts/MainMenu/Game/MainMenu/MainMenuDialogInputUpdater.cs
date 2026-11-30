using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.ModalDialog;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.Carousel;
using Game.Global.UserInited;
using Game.MainMenu.FutureUpdates;
using Game.MainMenu.ShopPacks;
using Game.Shared;
using Inputs;

namespace Game.MainMenu
{
	public class MainMenuDialogInputUpdater : IInputHandler
	{
		private readonly MainMenuModalDialogFactory _dialogFactory;

		private readonly GlobalModel _globalModel;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly IInitedModel _regionUserInitedModel;

		private readonly CommunityReferenceDescription _communityReferenceDescription;

		private readonly FutureUpdatesDialogModel _futureUpdatesDialogModel;

		private readonly SkinCenterShopPacksModel _shopPacksModel;

		private readonly CarouselModel<MainMenuShopPackCarouselItem> _shopPacksCarouselModel;

		private bool _needShowEarlyAccess;

		private bool _inProgress;

		private ModalDialogData _editNicknameDataModel;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public MainMenuDialogInputUpdater(MainMenuModalDialogFactory dialogFactory, MainMenuDialogView mainMenuDialogView, GlobalModel globalModel, MainMenuModel mainMenuModel, bool hasAnnouncements, bool isShopPacksWidgetShown, CarouselModel<MainMenuShopPackCarouselItem> shopPacksCarouselModel, NetworkStatusModel networkStatusModel, IInitedModel regionUserInitedModel, GlobalScreenContent globalScreenContent)
		{
		}

		private void OnPlayButtonClicked()
		{
		}

		private void OnReputationClicked()
		{
		}

		private void OnSkinCenterClicked()
		{
		}

		private void OnSettingsClicked()
		{
		}

		private void OnEditNicknameClicked()
		{
		}

		private void OnTelegramCommunityClicked()
		{
		}

		private void OnDiscordCommunityClicked()
		{
		}

		private void OnFutureUpdatesClicked()
		{
		}

		private void OnBattlePassWidgetClicked()
		{
		}

		private void OnShopPacksWidgetClicked()
		{
		}
	}
}
