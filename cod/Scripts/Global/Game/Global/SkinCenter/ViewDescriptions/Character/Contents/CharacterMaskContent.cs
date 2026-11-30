using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents
{
	[CreateAssetMenu(fileName = "CharacterMaskContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/Mask")]
	public class CharacterMaskContent : ScriptableObject
	{
		public Material[] Materials;

		public Mesh[] Lods;
	}
}
