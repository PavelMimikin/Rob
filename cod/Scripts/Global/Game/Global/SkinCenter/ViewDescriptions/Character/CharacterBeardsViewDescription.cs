using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterBeardsViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/BeardsViewDescription")]
	public class CharacterBeardsViewDescription : SkinCenterCellViewDescriptions<CharacterBeardDescription, CharacterBeardViewDescription>
	{
		[field: SerializeField]
		public SkinCenterEmptyCellViewDescription EmptyCell { get; private set; }
	}
}
