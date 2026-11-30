using System;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	[Serializable]
	public class UsableItemNotificationKeys
	{
		[field: SerializeField]
		public LocalizedString CantUseHealItemWithFullHealth { get; private set; }

		[field: SerializeField]
		public LocalizedString CantUseArmorPlateWithFullArmor { get; private set; }

		[field: SerializeField]
		public LocalizedString CantUseArmorPlateWithoutArmor { get; private set; }

		[field: SerializeField]
		public LocalizedString CantUseInPeaceZone { get; private set; }
	}
}
