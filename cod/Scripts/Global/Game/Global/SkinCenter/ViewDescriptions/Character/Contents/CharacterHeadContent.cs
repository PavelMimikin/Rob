using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents
{
	[CreateAssetMenu(fileName = "CharacterHeadContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/Head")]
	public class CharacterHeadContent : ScriptableObject
	{
		public Material Material;

		public Material BrowsMaterial;

		public Material TattooMaterial;

		public Mesh[] Lods;

		public Mesh[] BrowsLods;

		public Mesh[] EyelashesLods;

		public Mesh[] BaldLods;

		public Mesh[] BristleLods;
	}
}
