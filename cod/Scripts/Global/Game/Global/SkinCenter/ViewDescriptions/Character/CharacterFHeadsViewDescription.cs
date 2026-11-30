using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterFHeadsViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/FHeadsViewDescription")]
	public class CharacterFHeadsViewDescription : SkinCenterCellViewDescriptions<CharacterFHeadDescription, CharacterFHeadViewDescription>
	{
	}
}
