using System;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	[Serializable]
	public class CollectionKeys
	{
		[field: SerializeField]
		public LocalizedString RefreshPopupTitle { get; private set; }

		[field: SerializeField]
		public Text<int>.ReadOnly RefreshPopupDescription { get; private set; }
	}
}
