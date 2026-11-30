using Core.Updater;
using Game.Battle.Entities.BreakableEffect.Models;

namespace Game.Battle.Entities.BreakableEffect.Updaters
{
	public class BreakableEffectsResetBuildingsUpdater : IUpdater
	{
		private readonly ResetBuildingsListModel _resetBuildingsListModel;

		private readonly BreakableEffectsViewModel _breakableEffectsViewModel;

		private long _cachedTime;

		public BreakableEffectsResetBuildingsUpdater(BattleModel battleModel, BreakableEffectsViewModel breakableEffectsViewModel)
		{
		}

		public void Update()
		{
		}
	}
}
