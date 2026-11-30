using System;
using System.Collections.Generic;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.Entities.BreakableEffect.Models;
using Models.Models.WorldEntities;
using UnityEngine;

namespace Game.Battle.Entities.BreakableEffect.Updaters
{
	public class BreakableEffectGrenadeUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly TimeModel _timeModel;

		private readonly BreakableEffectsViewModel _breakableEffectsViewModel;

		private readonly List<ValueTuple<int, Vector3>> _overlapResultsTmp;

		public BreakableEffectGrenadeUpdater(BattleModel battleModel, BreakableEffectsViewModel breakableEffectsViewModel)
		{
		}

		public void Update()
		{
		}

		private void GrenadeExplosion(Vector3 position, float radius)
		{
		}
	}
}
