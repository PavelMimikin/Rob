using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents
{
	[CreateAssetMenu(fileName = "CharacterMarkTexturesContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/MarkTextures")]
	public class CharacterMarkTexturesContent : ScriptableObject
	{
		public Texture2D Texture;

		public Texture2D NormalMap;

		public Texture2D MaskMap;
	}
}
