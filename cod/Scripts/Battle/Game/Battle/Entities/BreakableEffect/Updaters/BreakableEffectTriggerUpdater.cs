using ClientCore.Time;
using Core;
using Core.Updater;
using Game.Battle.Entities.BreakableEffect.Models;
using UnityEngine;

namespace Game.Battle.Entities.BreakableEffect.Updaters
{
	public class BreakableEffectTriggerUpdater : IUpdater
	{
		private readonly TimeModel _timeModel;

		private readonly BreakableEffectsViewModel _breakableEffectsViewModel;

		public BreakableEffectTriggerUpdater(TimeModel timeModel, BreakableEffectsViewModel breakableEffectsViewModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void AddTrigger(BreakableEffectData breakableEffectData)
		{
		}

		private void RemoveTrigger(BreakableEffectData breakableEffectData)
		{
		}

		private void OnTriggerEnter(int spatialStructId, Collider entityCollider)
		{
		}
	}
}
