using System.Collections.Generic;
using Content;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.View;
using Game.Global.SkinCenter.ViewDescriptions;
using Models.Models.ShopPacks;

namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks
{
	public class SkinCenterShopPacksPresentationViewUpdater : IUpdater
	{
		private readonly ShopPackOwnershipModel _shopPackOwnership;

		private readonly SkinCenterShopPacksModel _skinCenterShopPacksModel;

		private readonly SkinCenterShopPacksView _view;

		private readonly INow _now;

		private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions;

		private readonly IComponentInstantiateContent<SkinCenterShopPackView> _packContent;

		private readonly IComponentInstantiateContent<SkinCenterSetPackView> _setPackContent;

		private readonly GlobalModel _globalModel;

		private readonly UpdaterPool _updaterPool;

		private readonly List<IUpdater> _updaters;

		private bool _presented;

		private int _presentedLoadVersion;

		private IRegisterDisposable _disposable;

		public SkinCenterShopPacksPresentationViewUpdater(ShopPackOwnershipModel shopPackOwnership, SkinCenterShopPacksModel skinCenterShopPacksModel, SkinCenterShopPacksView view, INow now, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<SkinCenterShopPackView> packContent, IComponentInstantiateContent<SkinCenterSetPackView> setPackContent, GlobalModel globalModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void CreatePresentation()
		{
		}

		private void DisposePresentation()
		{
		}
	}
}
