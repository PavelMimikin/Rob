using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[CreateAssetMenu(fileName = "CharacterTattooGradeViewDescriptions", menuName = "ScriptableObjects/Customizer/CharacterTattooGradeViewDescriptions")]
	public class CharacterTattooGradeViewDescriptions : ScriptableObject
	{
		[field: SerializeField]
		public TattooGradeViewDescription[] TattooGradeViewDescription { get; private set; }
	}
}
