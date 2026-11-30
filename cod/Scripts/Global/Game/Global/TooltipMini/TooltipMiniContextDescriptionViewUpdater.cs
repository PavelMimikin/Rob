using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Updater;
using UnityEngine.Localization;

namespace Game.Global.TooltipMini
{
	public class TooltipMiniContextDescriptionViewUpdater : IUpdater
	{
		private readonly SlotTooltipMiniView _tooltipView;

		private readonly TooltipMiniModel _tooltipModel;

		private TooltipMiniContext _context;

		[TupleElementNames(new string[] { "statName", "statValue" })]
		private readonly List<ValueTuple<LocalizedString, string>> _cacheProtectionData;

		public TooltipMiniContextDescriptionViewUpdater(SlotTooltipMiniView tooltipView, TooltipMiniModel tooltipModel)
		{
		}

		public void Update()
		{
		}
	}
}
