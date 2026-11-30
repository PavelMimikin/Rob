using Core;
using Core.Updater;
using Game.Global.SkinCenter.Context;
using Game.Global.SkinCenter.View;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.UI.SkinCenter;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks
{
	public class SkinCenterPackPreviewSelectedItemViewUpdater : IUpdater
	{
		private readonly SkinCenterContextsModel _contextsModel;

		private readonly SkinCenterShopPacksView _view;

		private ISkinCenterItemContext _selectedContext;

		public SkinCenterPackPreviewSelectedItemViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterShopPacksView view, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private ISkinCenterItemContext GetSelectedContext()
		{
			return null;
		}

		private void SetSelectedItem(ISkinCenterItemContext context)
		{
		}

		private void ClearSelectedItem()
		{
		}

		private LocalizedString GetDescription(ISkinCenterCellViewDescription cell)
		{
			return null;
		}
	}
}
