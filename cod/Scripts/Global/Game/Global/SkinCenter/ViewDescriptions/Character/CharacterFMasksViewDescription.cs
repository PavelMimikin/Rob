using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterFMasksViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/FMasksDescription")]
	public class CharacterFMasksViewDescription : SkinCenterCellViewDescriptions<CharacterMaskDescription, CharacterFMaskViewDescription>
	{
	}
}
