using System.Collections.Generic;
using Core.Updater;
using UnityEngine.Localization;

namespace Game.Global.TooltipMini;

public class TooltipMiniContextDescriptionViewUpdater : IUpdater
{
	private readonly SlotTooltipMiniView _tooltipView;

	private readonly TooltipMiniModel _tooltipModel;

	private TooltipMiniContext _context;

	private readonly List<(LocalizedString statName, string statValue)> _cacheProtectionData;

	public TooltipMiniContextDescriptionViewUpdater(SlotTooltipMiniView tooltipView, TooltipMiniModel tooltipModel)
	{
	}

	public void Update()
	{
	}
}
