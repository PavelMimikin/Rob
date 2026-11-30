using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterFBodiesViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/FBodiesViewDescription")]
	public class CharacterFBodiesViewDescription : SkinCenterCellViewDescriptions<CharacterFBodyDescription, CharacterFBodyViewDescription>
	{
	}
}
