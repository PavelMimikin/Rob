using Content.ContentWrappers;
using UI.Paginator;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.MainMenu
{
	public class KeyboardMouseMainMenuScreenContent : InputDeviceMainMenuScreenContent
	{
		[SerializeField]
		private AssetReference _shopPacksPageIndicatorView;

		public LoadedComponentContent<MainMenuDialogView> MainMenuDialogView { get; private set; }

		public PooledLoadedComponentContent<PageIndicatorView> ShopPacksPageIndicatorView { get; private set; }

		protected override void InnerOnAfterDeserialize()
		{
		}
	}
}
