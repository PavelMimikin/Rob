using System;
using System.Collections.Generic;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.Entities.BreakableEffect.Models;
using UnityEngine;

namespace Game.Battle.Entities.BreakableEffect.Updaters
{
	public class BreakableEffectShotUpdater : IUpdater
	{
		private readonly BreakableEffectsViewModel _breakableEffectsViewModel;

		private readonly CharactersShotsModel _charactersShotsModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TimeModel _timeModel;

		private long _charactersTickIndex;

		private long _targetTickIndex;

		private readonly List<ValueTuple<int, RaycastHit>> _raycastResultsTmp;

		public BreakableEffectShotUpdater(BattleModel battleModel, BreakableEffectsViewModel breakableEffectsViewModel)
		{
		}

		public void Update()
		{
		}

		private void UpdatePlayerShots()
		{
		}

		private void UpdateCharactersShots()
		{
		}

		private void RaycastShot(Vector3 startPos, Vector3 endPos)
		{
		}
	}
}
