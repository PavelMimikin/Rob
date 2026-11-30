using Content.ContentWrappers;
using Game.Global.CharacterCustomization;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle
{
	[CreateAssetMenu(menuName = "Game/Battle/Keyboard Mouse Start Game Screen Content")]
	public class KeyboardMouseStartGameScreenContent : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		protected AssetReference _characterCustomizationDialogView;

		public CachedLoadedComponentContent<KeyboardCharacterCustomizationDialogView> CustomizationDialogView { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
