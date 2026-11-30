using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.BreakableCollider;
using Game.Battle.Entities.BreakableEffect.Models;
using Game.Battle.EntityModel.BreakableColliderSet;
using Game.Battle.ParticleUtility;
using Game.Global.SoundEmit;

namespace Game.Battle.Entities.BreakableEffect.Updaters
{
	public class BreakableEffectViewUpdater : IUpdater
	{
		private class BreakableEffectInstance
		{
			public BreakableEffectData BreakableEffectData;

			public IDisposableContent<CompositeBreakableAnimationView> AnimationDisposable;

			public IDisposableContent<CompositeBreakableAnimationView> PostAnimationDisposable;

			public long StartTime;
		}

		private readonly BreakableEffectsViewModel _breakableEffectsViewModel;

		private readonly BreakableColliderHitTypeViewDescriptions _breakableColliderHitTypeViewDescriptions;

		private readonly ParticleSpawner _particleSpawner;

		private readonly SoundEmitter _soundEmitter;

		private readonly INow _now;

		private readonly Dictionary<BreakableEffectData, BreakableEffectInstance> _instances;

		public BreakableEffectViewUpdater(BreakableEffectsViewModel breakableEffectsViewModel, BreakableColliderHitTypeViewDescriptions breakableColliderHitTypeViewDescriptions, ParticleSpawner particleSpawner, SoundEmitter soundEmitter, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void StartBreakEffect(BreakableEffectData breakableEffectData)
		{
		}

		private void Dispose(BreakableEffectInstance instance)
		{
		}

		private void DisposeAnimation(BreakableEffectInstance instance)
		{
		}

		private void DisposePostAnimation(BreakableEffectInstance instance)
		{
		}
	}
}
