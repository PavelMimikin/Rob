using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.View;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;
using Models.Models.ShopPacks;
using Models.References.ShopPack;
using UI;

namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks
{
	public class SkinCenterPackPreviewOpenedViewUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterShopPackPreviewModel _previewModel;

		private readonly SkinCenterShopPacksModel _skinCenterShopPacksModel;

		private readonly ShopPackOwnershipModel _shopPackOwnership;

		private readonly SkinCenterShopPacksView _view;

		private readonly INow _now;

		private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions;

		private readonly Text<Money> _buyButtonText;

		private ShopPackDescription _openedPack;

		private long _openedPackEndTs;

		private int _purchasedLoadVersion;

		private bool _isOpenedPackPurchased;

		private bool? _isBuyButtonVisible;

		private bool? _isTimerOver;

		public SkinCenterPackPreviewOpenedViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterShopPacksModel skinCenterShopPacksModel, ShopPackOwnershipModel shopPackOwnership, SkinCenterShopPacksView view, INow now, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void ShowTimerOrHide(bool show, long endTs, long now)
		{
		}

		private void UpdateBuyButton()
		{
		}

		private void RefreshOfferIfStillListed()
		{
		}

		private void UpdatePurchasedState()
		{
		}

		private void SetOpenedPack(ShopPackDescription description)
		{
		}

		private void ClearOpenedPack()
		{
		}
	}
}
