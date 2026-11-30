using Content;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.View;
using Game.Global.UI.SkinCenter;
using Models.Models.ShopPacks;

namespace Game.Global.SkinCenter.UI
{
	public class SkinCenterShopPacksUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterShopPacksView _view;

		private readonly IUpdater _viewUpdater;

		private readonly IUpdater _cosmeticTooltipUpdater;

		private bool _isActive;

		private SkinCenterTab _lastTab;

		public SkinCenterShopPacksUpdater(SkinCenterDialogModel dialogModel, ShopPackOwnershipModel shopPackOwnership, SkinCenterShopPacksModel skinCenterShopPacksModel, SkinCenterShopPacksView view, GlobalModel globalModel, IComponentInstantiateContent<SkinCenterShopPackView> packContent, IComponentInstantiateContent<SkinCenterSetPackView> setPackContent, IComponentInstantiateContent<SkinCenterPackPreviewItemView> packPreviewItemContent, GlobalScreenContent globalScreenContent, INow now, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void ResetPackPreviewOnOpen(SkinCenterTab currentTab)
		{
		}

		private void ResetGenderToggleSwitch()
		{
		}
	}
}
