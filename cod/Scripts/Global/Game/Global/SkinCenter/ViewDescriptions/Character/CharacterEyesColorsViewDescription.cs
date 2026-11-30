using Core;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "EyesColorsViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/EyesColorsViewDescription")]
	public class CharacterEyesColorsViewDescription : ViewDescriptions<CharacterEyeColorDescription, CharacterEyesColorViewDescription>
	{
	}
}
