using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents
{
	[CreateAssetMenu(fileName = "CharacterKeychainMeshesContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/KeychainMeshes")]
	public class CharacterKeychainMeshesContent : ScriptableObject
	{
		public Mesh[] RingMeshes;

		public Mesh[] ChainMeshes;
	}
}
