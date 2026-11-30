using System.Collections.Generic;
using Content;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global.SkinCenter.Context;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.View;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;
using Models.References.ShopPack;

namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks
{
	public class SkinCenterPackPreviewPresentationViewUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterContextsModel _contextsModel;

		private readonly SkinCenterShopPackPreviewModel _previewModel;

		private readonly SkinCenterShopPacksView _view;

		private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions;

		private readonly IComponentInstantiateContent<SkinCenterPackPreviewItemView> _packPreviewItemContent;

		private readonly List<IUpdater> _updaters;

		private readonly List<ISkinCenterItemContext> _presentedContexts;

		private readonly List<bool> _alreadyOwned;

		private IRegisterDisposable _disposable;

		private float _shineEndTime;

		private ShopPackDescription _presentedPack;

		private CharacterSexDescription _presentedSex;

		public SkinCenterPackPreviewPresentationViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterShopPacksView view, IComponentInstantiateContent<SkinCenterPackPreviewItemView> packPreviewItemContent, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateRevealShine()
		{
		}

		private void StartRevealShine()
		{
		}

		private int GetNextRevealIndex(int fromIndex)
		{
			return 0;
		}

		private bool NeedCreatePresentation()
		{
			return false;
		}

		private void CreatePresentation()
		{
		}

		private bool KeepRevealShine(int contextsCount)
		{
			return false;
		}

		private void DisposePresentation()
		{
		}

		private void DisposePresentation(bool keepRevealShine)
		{
		}
	}
}
