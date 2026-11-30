using System;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	[Serializable]
	public class FriendlyKillKeys
	{
		[field: SerializeField]
		public LocalizedString Header { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }

		[field: SerializeField]
		public LocalizedString Confirm { get; private set; }
	}
}
