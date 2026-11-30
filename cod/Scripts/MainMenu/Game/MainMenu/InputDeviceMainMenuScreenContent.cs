using Content.ContentWrappers;
using Game.MainMenu.FutureUpdates;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.MainMenu
{
	public abstract class InputDeviceMainMenuScreenContent : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		protected AssetReference _mainMenuDialogView;

		[SerializeField]
		protected AssetReference _characterCustomizationDialogView;

		[SerializeField]
		private AssetReference _futureUpdatesDialogView;

		[SerializeField]
		private AssetReference _futureUpdatesPanelView;

		public LoadedComponentContent<FutureUpdatesDialogView> FutureUpdatesDialogView { get; private set; }

		public LoadedComponentContent<FutureUpdatesPanelView> FutureUpdatesPanelView { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		protected virtual void InnerOnAfterDeserialize()
		{
		}
	}
}
