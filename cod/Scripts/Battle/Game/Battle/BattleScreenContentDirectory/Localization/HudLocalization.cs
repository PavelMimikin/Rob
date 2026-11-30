using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	public class HudLocalization : ScriptableObject
	{
		[field: SerializeField]
		public LocalizedString ImmuneDamagePopup { get; private set; }

		[field: SerializeField]
		public LocalizedString IncognitoInCityOngoingPlaytest { get; private set; }
	}
}
