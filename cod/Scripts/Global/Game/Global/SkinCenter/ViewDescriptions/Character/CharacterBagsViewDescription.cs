using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	public class CharacterBagsViewDescription : SkinCenterCellViewDescriptions<CharacterBagDescription, CharacterBagViewDescription>
	{
		[field: SerializeField]
		public CharacterBagViewDescription CopBag { get; private set; }
	}
}
