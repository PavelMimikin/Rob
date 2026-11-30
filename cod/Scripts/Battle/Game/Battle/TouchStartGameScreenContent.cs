using Content.ContentWrappers;
using Game.Global.CharacterCustomization;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle
{
	[CreateAssetMenu(menuName = "Game/Battle/Touch Start Game Screen Content")]
	public class TouchStartGameScreenContent : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		protected AssetReference _characterCustomizationDialogView;

		public CachedLoadedComponentContent<TouchCharacterCustomizationDialogView> CustomizationDialogView { get; private set; }

		public void OnAfterDeserialize()
		{
		}

		public void OnBeforeSerialize()
		{
		}
	}
}
