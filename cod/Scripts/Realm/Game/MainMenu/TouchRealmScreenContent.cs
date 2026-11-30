using Content.ContentWrappers;
using Game.Realm;
using Game.Realm.Map;
using Game.Realm.ScreenContent;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.MainMenu
{
	public class TouchRealmScreenContent : InputDeviceRealmScreenContent
	{
		[SerializeField]
		private AssetReference _realmUiView;

		[SerializeField]
		private AssetReference _confiscationDialogView;

		public CachedLoadedComponentContent<TouchRealmUiView> RealmUiView { get; private set; }

		public CachedLoadedComponentContent<ConfiscationPopupView> ConfiscationDialogView { get; private set; }

		protected override void InnerOnAfterDeserialize()
		{
		}
	}
}
