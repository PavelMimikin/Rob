using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.View;
using Game.Global.SkinCenter.ViewDescriptions;
using Models.References.ShopPack;

namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks
{
	public class SkinCenterShopPackSelectedViewUpdater : IUpdater
	{
		private readonly SkinCenterShopPacksModel _skinCenterShopPacksModel;

		private readonly SkinCenterShopPacksView _view;

		private readonly INow _now;

		private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions;

		private ShopPackDescription _selectedPack;

		private SkinCenterShopPacksViewDescription _viewDescription;

		private long _selectedPackEndTs;

		private bool _isBackgroundLoaded;

		private bool _isPacksLoaded;

		public SkinCenterShopPackSelectedViewUpdater(SkinCenterShopPacksModel skinCenterShopPacksModel, SkinCenterShopPacksView view, INow now, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void ShowTimerOrHide(bool show, long endTs)
		{
		}

		private void SetPacksLoaded(bool isLoaded)
		{
		}

		private void UpdateLoadState()
		{
		}

		private void SetLoadedState()
		{
		}

		private void SetLoadState()
		{
		}

		private void SetPreviewBackground()
		{
		}

		private void Dispose()
		{
		}
	}
}
