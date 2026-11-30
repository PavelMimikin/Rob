using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.UI.Views;

namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks
{
	public class SkinCenterShopPackGenderToggleSwitchViewUpdater : IUpdater
	{
		private readonly SkinCenterShopPackPreviewModel _previewModel;

		private readonly SkinCenterGenderToggleSwitchView _view;

		private bool _isActive;

		public SkinCenterShopPackGenderToggleSwitchViewUpdater(SkinCenterShopPackPreviewModel previewModel, SkinCenterGenderToggleSwitchView view)
		{
		}

		public void Update()
		{
		}

		private void SetStateNoAnim()
		{
		}

		private int GetState()
		{
			return 0;
		}
	}
}
