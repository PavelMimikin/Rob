using System;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	[Serializable]
	public class GlobalNotificationKeys
	{
		[Serializable]
		public class CriminalStrings
		{
			[field: SerializeField]
			public Text<string, int> ArrestReward { get; private set; }

			[field: SerializeField]
			public Text<string> WantedPlayer { get; private set; }

			[field: SerializeField]
			public Text<string> ArrestedRobber { get; private set; }
		}

		[field: SerializeField]
		public LocalizedString NameWithTag { get; private set; }

		[field: SerializeField]
		public Text<string, string, string>.ReadOnly NameWithTagAndId { get; private set; }

		[field: SerializeField]
		public LocalizedString NameWithDangerIcon { get; private set; }

		[field: SerializeField]
		public LocalizedString SettlementName { get; private set; }

		[field: SerializeField]
		public CriminalStrings CriminalKeys { get; private set; }

		[Header("---Close Room Localization---")]
		[field: SerializeField]
		public LocalizedString CloseRoomNotify { get; private set; }

		[field: SerializeField]
		public LocalizedString CloseRoomMessage { get; private set; }

		[field: SerializeField]
		public LocalizedString CloseRoomAndReturnCopPresetMessage { get; private set; }

		[field: SerializeField]
		public LocalizedString CloseRoomAndLostInventoryMessage { get; private set; }
	}
}
