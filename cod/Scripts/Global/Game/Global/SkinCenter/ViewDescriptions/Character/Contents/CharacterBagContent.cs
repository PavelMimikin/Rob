using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents
{
	[CreateAssetMenu(fileName = "CharacterBagContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/Bag")]
	public class CharacterBagContent : ScriptableObject
	{
		public Material BagMaterial;

		public Material StrapMaterial;

		public Mesh[] Lods;
	}
}
