using Core.Updater;
using Game.Common;
using Game.Global.Localization;
using Game.Global.TooltipMini;

namespace Game.Battle.TooltipMini
{
	public class BattleTooltipMiniContextItemViewUpdater : IUpdater
	{
		private readonly SlotTooltipMiniView _tooltipView;

		private readonly TooltipMiniModel _tooltipModel;

		private readonly BattleScreenContent _battleScreenContent;

		private TooltipMiniContext _context;

		private readonly GlobalLocalizationKeys _localizationKeys;

		public BattleTooltipMiniContextItemViewUpdater(SlotTooltipMiniView tooltipView, BattleScreenContent battleScreenContent, TooltipMiniModel tooltipModel, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
