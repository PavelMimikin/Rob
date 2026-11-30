using System.Numerics;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.Entities.BreakableEffect.Models;

namespace Game.Battle.Entities.BreakableEffect.Updaters
{
	public class BreakableEffectsResetZonesUpdater : IUpdater
	{
		private readonly BreakableEffectsViewModel _breakableEffectsViewModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TimeModel _timeModel;

		public BreakableEffectsResetZonesUpdater(BattleModel battleModel, BreakableEffectsViewModel breakableEffectsViewModel)
		{
		}

		public void Update()
		{
		}

		private bool CheckZoneEmpty(BreakableEffectZoneData zoneData, Vector3 playerPosition)
		{
			return false;
		}
	}
}
