using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents
{
	[CreateAssetMenu(fileName = "CharacterHairMaterialsContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/HairMaterials")]
	public class CharacterHairMaterialsContent : ScriptableObject
	{
		public Material[] Materials;

		public Material[] DetailMaterials;
	}
}
