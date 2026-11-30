using Core;
using Core.Updater;
using Game.Common;
using Game.Global.TooltipMini;
using Game.Shared.Models;

namespace Game.Battle.TooltipMini
{
	public class BattleTooltipMiniViewUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public BattleTooltipMiniViewUpdater(SlotTooltipMiniView tooltipView, BattleScreenContent battleScreenContent, GlobalUISoundModel uiSoundModel, TooltipMiniModel tooltipModel, IRegisterDisposable disposable, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
