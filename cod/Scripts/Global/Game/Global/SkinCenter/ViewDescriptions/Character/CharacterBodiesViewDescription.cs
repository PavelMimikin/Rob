using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterBodiesViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/BodiesViewDescription")]
	public class CharacterBodiesViewDescription : SkinCenterCellViewDescriptions<CharacterBodyDescription, CharacterBodyViewDescription>
	{
	}
}
