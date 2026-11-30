using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents
{
	[CreateAssetMenu(fileName = "CharacterBodyContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/Body")]
	public class CharacterBodyContent : ScriptableObject
	{
		public Material[] Materials;

		public Mesh[] Lods;

		public Mesh[] StrapLods;
	}
}
