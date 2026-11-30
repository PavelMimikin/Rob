using System;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	[Serializable]
	public class SideMenuKeys
	{
		[field: SerializeField]
		public LocalizedString PlayerUidCopied { get; private set; }

		[field: SerializeField]
		public LocalizedString LeaveGameTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString EmptyCodex { get; private set; }

		[field: SerializeField]
		public Text ToMainMenu { get; private set; }

		[field: SerializeField]
		public Text ExitGame { get; private set; }

		[Header("Leave Game Descriptions")]
		[field: SerializeField]
		public Text LeaveGameWithTimerDescription { get; private set; }

		[field: SerializeField]
		public Text LeaveGameWithLostInventoryDescription { get; private set; }

		[field: SerializeField]
		public Text LeaveGameInEnemyPlotDescription { get; private set; }
	}
}
