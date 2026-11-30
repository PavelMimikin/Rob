using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterHairsViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/HairsViewDescription")]
	public class CharacterHairsViewDescription : SkinCenterCellViewDescriptions<CharacterHairDescription, CharacterHairViewDescription>
	{
	}
}
