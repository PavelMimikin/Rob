using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterMasksViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/MasksViewDescription")]
	public class CharacterMasksViewDescription : SkinCenterCellViewDescriptions<CharacterMaskDescription, CharacterMaskViewDescription>
	{
	}
}
