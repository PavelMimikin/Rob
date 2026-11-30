using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterHeadsViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/HeadsViewDescription")]
	public class CharacterHeadsViewDescription : SkinCenterCellViewDescriptions<CharacterHeadDescription, CharacterHeadViewDescription>
	{
	}
}
