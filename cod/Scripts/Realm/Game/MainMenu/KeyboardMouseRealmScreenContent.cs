using Content.ContentWrappers;
using Game.Realm;
using Game.Realm.Map;
using Game.Realm.ScreenContent;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.MainMenu
{
	public class KeyboardMouseRealmScreenContent : InputDeviceRealmScreenContent
	{
		[SerializeField]
		private AssetReference _realmUiView;

		[SerializeField]
		private AssetReference _confiscationDialogView;

		public CachedLoadedComponentContent<KeyboardRealmUiView> RealmUiView { get; private set; }

		public CachedLoadedComponentContent<KeyboardConfiscationPopupView> ConfiscationDialogView { get; private set; }

		protected override void InnerOnAfterDeserialize()
		{
		}
	}
}
