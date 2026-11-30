using Core;
using Core.Updater;
using Game.Battle.Entities.BreakableEffect.Models;
using Game.Common;
using Game.Locations;

namespace Game.Battle.Entities.BreakableEffect.Updaters
{
	public class BreakableEffectsViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly BreakableEffectsViewModel _breakableEffectsViewModel;

		public BreakableEffectsViewUpdater(BattleModel battleModel, BattleScreenContent content, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void ClearChangedEffects()
		{
		}
	}
}
