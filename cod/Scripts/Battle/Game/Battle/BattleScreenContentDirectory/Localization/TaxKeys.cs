using System;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	[Serializable]
	public class TaxKeys
	{
		[field: SerializeField]
		public LocalizedString TaxPointTakeButton { get; private set; }

		[field: SerializeField]
		public LocalizedString TooltipTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString TooltipDescription1 { get; private set; }

		[field: SerializeField]
		public LocalizedString TooltipDescription2 { get; private set; }
	}
}
