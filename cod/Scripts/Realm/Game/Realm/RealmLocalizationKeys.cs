using UnityEngine;
using UnityEngine.Localization;

namespace Game.Realm
{
	public class RealmLocalizationKeys : ScriptableObject
	{
		[field: SerializeField]
		public LocalizedString BattleSoloEntry { get; private set; }

		[field: SerializeField]
		public LocalizedString BattlePartyEntry { get; private set; }

		[field: SerializeField]
		public LocalizedString InfoPanelSellingBonus { get; private set; }

		[field: Header("Notifications and errors")]
		[field: SerializeField]
		public LocalizedString StartPartyBattleNotFullDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString PlayerHasNoHome { get; private set; }

		[field: SerializeField]
		public LocalizedString SectorCenterByHomeIsNotAvailable { get; private set; }

		[field: SerializeField]
		public LocalizedString SectorCenterIsNotAvailable { get; private set; }

		[field: SerializeField]
		public LocalizedString SectorCenterNotAvailableForPartyMembers { get; private set; }
	}
}
