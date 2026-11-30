using Content;
using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.View;
using Game.Global.SkinCenter.ViewDescriptions;
using Models.Models.ShopPacks;
using Models.References.ShopPack;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks
{
	public class SkinCenterShopPackViewUpdater : IUpdater
	{
		private readonly SkinCenterShopPacksModel _model;

		private readonly ShopPackDescription _description;

		private readonly INow _now;

		private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions;

		private readonly ILoadedContent<Sprite> _background;

		private readonly LocalizedString _header;

		private readonly SkinCenterShopPackView.State _state;

		private readonly SkinCenterShopPackView _view;

		private readonly long _endTs;

		private IDisposableContent<SkinCenterShopPackView> _content;

		private bool _isBackgroundLoaded;

		public SkinCenterShopPackViewUpdater(SkinCenterShopPacksModel model, ShopPackDescription description, SkinCenterShopPacksViewDescriptions viewDescriptions, ShopPackOwnershipModel shopPackOwnership, Transform container, INow now, IComponentInstantiateContent<SkinCenterShopPackView> packContentTemplate, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private static long GetCardEndTs(SkinCenterShopPacksModel model, ShopPackDescription description)
		{
			return 0L;
		}

		private void UpdateLoadState()
		{
		}

		private void SetLoadState()
		{
		}

		private void SetLoadedState()
		{
		}

		private void Dispose()
		{
		}
	}
}
