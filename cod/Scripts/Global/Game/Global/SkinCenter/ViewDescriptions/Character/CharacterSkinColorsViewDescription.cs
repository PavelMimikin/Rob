using Core;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterSkinColorsViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/SkinColorsViewDescription")]
	public class CharacterSkinColorsViewDescription : ViewDescriptions<CharacterSkinColorDescription, CharacterSkinColorViewDescription>
	{
	}
}
