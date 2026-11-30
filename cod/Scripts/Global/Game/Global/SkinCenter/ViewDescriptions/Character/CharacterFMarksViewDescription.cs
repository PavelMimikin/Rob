using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "FMarksViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/FMarksViewDescription")]
	public class CharacterFMarksViewDescription : SkinCenterCellViewDescriptions<CharacterFMarkDescription, CharacterFMarkViewDescription>
	{
		[field: SerializeField]
		public SkinCenterEmptyCellViewDescription EmptyCell { get; private set; }
	}
}
