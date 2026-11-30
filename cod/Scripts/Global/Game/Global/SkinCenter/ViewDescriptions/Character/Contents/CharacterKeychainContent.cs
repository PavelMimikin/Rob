using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents
{
	[CreateAssetMenu(fileName = "CharacterKeychainContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/Keychain")]
	public class CharacterKeychainContent : ScriptableObject
	{
		public Material[] Materials;

		public Material ChainMaterial;

		public Mesh[] Lods;
	}
}
