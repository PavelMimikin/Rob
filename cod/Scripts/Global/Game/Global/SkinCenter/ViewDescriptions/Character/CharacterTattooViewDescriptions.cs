using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Tattoo;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterTattooViewDescriptions", menuName = "ScriptableObjects/ViewDescription/Customizer/CharacterTattooViewDescriptions")]
	public class CharacterTattooViewDescriptions : SkinCenterCellViewDescriptions<TattooDescription, CharacterTattooSetViewDescription>
	{
		[field: SerializeField]
		public SkinCenterEmptyCellViewDescription EmptyCell { get; private set; }

		[field: SerializeField]
		public CharacterBodyViewDescription Body { get; private set; }
	}
}
