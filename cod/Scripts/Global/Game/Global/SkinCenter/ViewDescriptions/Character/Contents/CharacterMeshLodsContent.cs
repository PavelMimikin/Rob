using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents
{
	[CreateAssetMenu(fileName = "CharacterMeshLodsContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/MeshLods")]
	public class CharacterMeshLodsContent : ScriptableObject
	{
		public Mesh[] Lods;
	}
}
