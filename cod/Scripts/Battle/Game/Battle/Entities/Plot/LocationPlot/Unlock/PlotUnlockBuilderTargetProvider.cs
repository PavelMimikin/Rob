using Game.Battle.Target;
using Game.Targets;
using Models.Models.PlotSlot;

namespace Game.Battle.Entities.Plot.LocationPlot.Unlock
{
	public class PlotUnlockBuilderTargetProvider : TargetProvider
	{
		private readonly BattleModel _battleModel;

		private readonly PlotSlotModel _plotSlotModel;

		private readonly PlotUnlockBuilderTargetActions _targetActions;

		private readonly LocalizationKeys _localizationKeys;

		public PlotUnlockBuilderTargetProvider(BattleModel battleModel, PlotUnlockBuilderTargetActions targetActions, LocalizationKeys localizationKeys)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
