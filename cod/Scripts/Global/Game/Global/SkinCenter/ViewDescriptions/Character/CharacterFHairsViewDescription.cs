using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterFHairsViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/FHairsViewDescription")]
	public class CharacterFHairsViewDescription : SkinCenterCellViewDescriptions<CharacterFHairDescription, CharacterFHairViewDescription>
	{
	}
}
