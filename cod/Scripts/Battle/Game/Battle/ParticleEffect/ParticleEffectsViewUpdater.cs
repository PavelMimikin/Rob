using System;
using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Models.RegularGrid;

namespace Game.Battle.ParticleEffect
{
	public class ParticleEffectsViewUpdater : IUpdater
	{
		private readonly Models.RegularGrid.RegularGrid _regularGrid;

		private readonly INow _now;

		private readonly ParticleEffectViewDescriptions _particleEffectViewDescriptions;

		private readonly Dictionary<int, IDisposableContent<ParticleEffectAnimationView>> _activeParticleSystems;

		private readonly List<ValueTuple<long, IDisposableContent<ParticleEffectAnimationView>>> _hideParticleSystems;

		private readonly ParticleEffectsModel _particleEffectsModel;

		private readonly IUpdater _gridUpdater;

		public ParticleEffectsViewUpdater(BattleModel battleModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateActiveParticleSystems()
		{
		}

		private void RemoveExistingParticles()
		{
		}

		private void AddNewParticles()
		{
		}

		private void UpdateHideParticleSystems()
		{
		}

		private void StartElement(int id)
		{
		}

		private void StopElement(int id)
		{
		}

		private void Dispose()
		{
		}
	}
}
