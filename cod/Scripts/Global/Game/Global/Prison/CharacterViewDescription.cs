using Game.Global.SkinCenter.ViewDescriptions.Character;
using UnityEngine;

namespace Game.Global.Prison
{
	[CreateAssetMenu(fileName = "CharacterViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/CharacterViewDescription", order = 0)]
	public class CharacterViewDescription : ScriptableObject
	{
		[field: Header("Man")]
		[field: SerializeField]
		public CharacterBodyViewDescription ManBody { get; private set; }

		[field: Header("Woman")]
		[field: SerializeField]
		public CharacterFBodyViewDescription WomanBody { get; private set; }
	}
}
