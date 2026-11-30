using AK.Wwise;
using Content.ContentWrappers;
using Game.Global;
using Game.Global.CharacterCustomization;
using UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle
{
	public class StartGameScreenContent : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _customizationScene;

		[SerializeField]
		private Bank _gameStartBank;

		[field: SerializeField]
		public KeyboardMouseStartGameScreenContent KeyboardMouseStartGameScreenContent { get; set; }

		[field: SerializeField]
		public TouchStartGameScreenContent TouchStartGameScreenContent { get; set; }

		[field: SerializeField]
		public string LocationId { get; private set; }

		[field: SerializeField]
		public string BattleModeId { get; private set; }

		[field: SerializeField]
		public NicknameValidationDescription NicknameValidationDescription { get; private set; }

		[field: SerializeField]
		public Text EditNicknameTitle { get; private set; }

		public SceneContent<CharacterCustomizationSceneView> CustomizationScene { get; private set; }

		public SoundBankContent GameStartBankContent { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
