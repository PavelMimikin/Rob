using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "FMakeupsViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/FMakeupsViewDescription")]
	public class CharacterFMakeupsViewDescription : SkinCenterCellViewDescriptions<CharacterFMakeupDescription, CharacterFMakeupViewDescription>
	{
		[field: SerializeField]
		public SkinCenterEmptyCellViewDescription EmptyCell { get; private set; }
	}
}
