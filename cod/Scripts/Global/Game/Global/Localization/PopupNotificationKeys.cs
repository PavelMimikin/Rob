using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Localization
{
	public class PopupNotificationKeys : ScriptableObject
	{
		[field: Header("Title Text")]
		[field: SerializeField]
		public LocalizedString ReadyDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString InviteDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString BecomeRobberDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString PoliceReinforcementDescription { get; private set; }

		[field: Header("Notifications")]
		[field: SerializeField]
		public LocalizedString ErrorOccured { get; private set; }

		[field: SerializeField]
		public LocalizedString PartyNotFound { get; private set; }

		[field: SerializeField]
		public LocalizedString NotEnoughMoney { get; private set; }

		[field: SerializeField]
		public LocalizedString NeedOpenBankAccount { get; private set; }

		[field: SerializeField]
		public Text<System.TimeSpan>.ReadOnly ConnectionAttemptsLimit { get; private set; }

		[field: Header("Other")]
		[field: SerializeField]
		public LocalizedString NameWithTag { get; private set; }

		[field: Header("ClanBattle")]
		[field: SerializeField]
		public LocalizedString ClanBetPhaseStart { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanBetPhaseStartForConquestObjects { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanBetPhaseStartForSectors { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanBattlePhaseStart { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanBattlePhaseStartForConquestObjects { get; private set; }

		[field: SerializeField]
		public LocalizedString ClanBattlePhaseStartForSectors { get; private set; }
	}
}
