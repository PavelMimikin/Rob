using AK.Wwise;
using Content.ContentWrappers;
using Game.Global;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Game.MainMenu.FutureUpdates;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.MainMenu
{
	public class MainMenuScreenContent : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _scene;

		[field: SerializeField]
		public KeyboardMouseMainMenuScreenContent KeyboardMouse { get; private set; }

		[field: SerializeField]
		public TouchMainMenuScreenContent Touch { get; private set; }

		[field: SerializeField]
		public Event MainClick { get; private set; }

		public SceneContent<MainMenuSceneView> Scene { get; private set; }

		[field: SerializeField]
		public MainMenuLocalization MainMenuLocalization { get; private set; }

		[field: SerializeField]
		public NicknameValidationDescription NicknameValidationDescription { get; private set; }

		[field: SerializeField]
		public CustomizerViewDescription CustomizerViewDescription { get; private set; }

		[field: SerializeField]
		public FutureUpdatesViewDescription FutureUpdatesViewDescription { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
