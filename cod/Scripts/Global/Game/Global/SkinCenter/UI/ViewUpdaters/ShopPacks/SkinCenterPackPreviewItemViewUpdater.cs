using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.Context;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.View;
using Game.Global.SkinCenter.ViewDescriptions;
using UnityEngine;

namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks
{
	public class SkinCenterPackPreviewItemViewUpdater : IUpdater
	{
		private readonly ISkinCenterItemContext _context;

		private readonly SkinCenterShopPackPreviewModel _previewModel;

		private readonly int _index;

		private readonly bool _alreadyOwned;

		private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions;

		private readonly SkinCenterPackPreviewItemView _view;

		private IDisposableContent<SkinCenterPackPreviewItemView> _content;

		private bool? _isIconLoaded;

		private bool _isOwned;

		private bool? _isLocked;

		private bool? _isRevealShining;

		public SkinCenterPackPreviewItemViewUpdater(ISkinCenterItemContext context, SkinCenterShopPackPreviewModel previewModel, int index, bool alreadyOwned, Transform container, float positionX, IComponentInstantiateContent<SkinCenterPackPreviewItemView> itemContentTemplate, SkinCenterShopPacksViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateState()
		{
		}

		private bool IsOwnedRevealed()
		{
			return false;
		}

		private void UpdateRevealShine()
		{
		}

		private void UpdateLoadState()
		{
		}

		private void SetLoadedState(Sprite icon)
		{
		}

		private void SetLoadState()
		{
		}

		private void Dispose()
		{
		}
	}
}
