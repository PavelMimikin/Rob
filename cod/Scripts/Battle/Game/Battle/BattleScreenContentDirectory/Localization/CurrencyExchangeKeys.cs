using System;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	[Serializable]
	public class CurrencyExchangeKeys
	{
		[field: Header("Tooltip")]
		[field: SerializeField]
		public LocalizedString TooltipTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString TooltipDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString TooltipBuyLimitTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString TooltipSellLimitTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString TooltipLimitMaximum { get; private set; }

		[field: SerializeField]
		public LocalizedString TooltipLimitRemaining { get; private set; }

		[field: Header("Hints")]
		[field: SerializeField]
		public LocalizedString EnterAmountHint { get; private set; }

		[field: SerializeField]
		public LocalizedString NotEnoughHint { get; private set; }

		[field: SerializeField]
		public LocalizedString ReachLimitHint { get; private set; }
	}
}
