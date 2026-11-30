using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Tattoo;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterFTattooViewDescriptions", menuName = "ScriptableObjects/ViewDescription/Customizer/CharacterFTattooViewDescriptions")]
	public class CharacterFTattooViewDescriptions : SkinCenterCellViewDescriptions<TattooDescription, CharacterTattooSetViewDescription>
	{
		[field: SerializeField]
		public SkinCenterEmptyCellViewDescription EmptyCell { get; private set; }

		[field: SerializeField]
		public CharacterFBodyViewDescription FBody { get; private set; }
	}
}
