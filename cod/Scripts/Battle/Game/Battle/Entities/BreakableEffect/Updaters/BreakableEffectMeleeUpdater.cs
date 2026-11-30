using System;
using System.Collections.Generic;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.Entities.BreakableEffect.Models;
using UnityEngine;

namespace Game.Battle.Entities.BreakableEffect.Updaters
{
	public class BreakableEffectMeleeUpdater : IUpdater
	{
		private readonly CharactersMeleeAttackModel _charactersMeleeAttackModel;

		private readonly TimeModel _timeModel;

		private readonly BreakableEffectsViewModel _breakableEffectsViewModel;

		private readonly List<ValueTuple<int, RaycastHit>> _raycastResults;

		private long _tickIndex;

		public BreakableEffectMeleeUpdater(BattleModel battleModel, BreakableEffectsViewModel breakableEffectsViewModel)
		{
		}

		public void Update()
		{
		}

		private void RaycastMelee(Vector3 origin, Vector3 direction)
		{
		}
	}
}
