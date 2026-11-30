using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Content;
using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Inputs;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.View;
using Game.Global.SkinCenter.ViewDescriptions;
using Models.Models.ShopPacks;

namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks
{
	public class SkinCenterSetPackViewUpdater : IUpdater
	{
		private readonly SetPackModel _setPackModel;

		private readonly INow _now;

		private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions;

		private readonly SkinCenterSetPackView _view;

		private readonly List<IUpdater> _updaters;

		private readonly InputModel _tooltipInputModel;

		private IDisposableContent<SkinCenterSetPackView> _content;

		public SkinCenterSetPackViewUpdater(SkinCenterShopPacksModel model, [In][IsReadOnly] ref SetPackModel setPackModel, SkinCenterShopPacksViewDescriptions viewDescriptions, SkinCenterShopPacksView view, INow now, ShopPackOwnershipModel shopPackOwnership, IComponentInstantiateContent<SkinCenterShopPackView> packContentTemplate, IComponentInstantiateContent<SkinCenterSetPackView> setPackContentTemplate, GlobalModel globalModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void AddTooltipUpdaters(GlobalModel globalModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		private void Dispose()
		{
		}
	}
}
