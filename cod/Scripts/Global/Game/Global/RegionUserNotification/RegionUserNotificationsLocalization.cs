using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.RegionUserNotification
{
	[CreateAssetMenu(fileName = "RegionUserNotificationsLocalization", menuName = "ScriptableObjects/Localizations/RegionUserNotificationsLocalization")]
	public class RegionUserNotificationsLocalization : ScriptableObject
	{
		[field: SerializeField]
		public LocalizedString KickedFromParty { get; private set; }

		[field: SerializeField]
		public LocalizedString PartyEnterError { get; private set; }

		[field: SerializeField]
		public LocalizedString PartySettlementLimit { get; private set; }

		[field: SerializeField]
		public LocalizedString FindBattleError { get; private set; }

		[field: SerializeField]
		public LocalizedString FindClanBattleLimit { get; private set; }

		[field: SerializeField]
		public LocalizedString JoinSettlementLimit { get; private set; }

		[field: SerializeField]
		public LocalizedString JoinSectorCenterLimit { get; private set; }

		[field: SerializeField]
		public LocalizedString PartySectorCenterLimit { get; private set; }

		[field: SerializeField]
		public LocalizedString PlotEvicted { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanJoined { get; private set; }
	}
}
