using Core;
using Models.References.Character.Customizer;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterHairColorsViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/HairColorsViewDescription")]
	public class CharacterHairColorsViewDescription : ViewDescriptions<CharacterHairColorDescription, CharacterHairColorViewDescription>
	{
		[field: SerializeField]
		public LocalizedString BeardColorTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString BeardExtraColorTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString HairColorTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString HairExtraColorTitle { get; private set; }
	}
}
