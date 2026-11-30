using System.Collections.Generic;
using Content;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.View;
using Game.Global.UI.SkinCenter;
using Game.Shared.Models;
using Models.Models.ShopPacks;

namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks
{
	public class SkinCenterShopPacksViewUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterShopPacksView _view;

		private readonly List<IUpdater> _shopPacksUpdaters;

		private readonly List<IUpdater> _packPreviewUpdaters;

		public SkinCenterShopPacksViewUpdater(SkinCenterDialogModel dialogModel, ShopPackOwnershipModel shopPackOwnership, SkinCenterShopPacksModel skinCenterShopPacksModel, SkinCenterShopPacksView view, GlobalUISoundModel uiSoundModel, INow now, IComponentInstantiateContent<SkinCenterShopPackView> packContent, IComponentInstantiateContent<SkinCenterSetPackView> setPackContent, IComponentInstantiateContent<SkinCenterPackPreviewItemView> packPreviewItemContent, GlobalScreenContent globalScreenContent, GlobalModel globalModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
