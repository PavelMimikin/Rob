using System;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	[Serializable]
	public class LocationNotificationKeys
	{
		[field: SerializeField]
		public LocalizedString RentDialogHeader { get; private set; }

		[field: SerializeField]
		public Text RentDialogDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString CantMovePlot { get; private set; }

		[field: SerializeField]
		public LocalizedString SettlementNoFreeSlot { get; private set; }

		[field: SerializeField]
		public Text<long> CantMovePlotWhenRaidLockActive { get; private set; }
	}
}
