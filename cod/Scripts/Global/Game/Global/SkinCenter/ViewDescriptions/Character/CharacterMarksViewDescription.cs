using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "MarksViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/MarksViewDescription")]
	public class CharacterMarksViewDescription : SkinCenterCellViewDescriptions<CharacterMarkDescription, CharacterMarkViewDescription>
	{
		[field: SerializeField]
		public SkinCenterEmptyCellViewDescription EmptyCell { get; private set; }
	}
}
