using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.CharacterLaunderer
{
	public class CharacterLaundererViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public LocalizedString TargetLennyName { get; private set; }

		[field: SerializeField]
		public Text TargetSupplies { get; private set; }
	}
}
