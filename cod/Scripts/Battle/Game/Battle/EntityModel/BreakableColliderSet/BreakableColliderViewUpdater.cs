using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.BreakableCollider;
using Game.Battle.ParticleUtility;
using Game.Global.SoundEmit;
using Models.Models.BreakableCollider;
using Models.Models.BreakableColliderHits;
using Models.References.BreakableCollider;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class BreakableColliderViewUpdater : IStoppedUpdater
	{
		private readonly BreakableColliderView _view;

		private readonly int _index;

		private readonly int _animatedTime;

		private readonly BreakableColliderSetEntityModel _entityModel;

		private readonly BreakableColliderHitTypeViewDescriptions _breakableColliderHitTypeViewDescriptions;

		private readonly BreakableColliderViewDescription _viewDescription;

		private readonly ParticleSpawner _particleSpawner;

		private readonly SoundEmitter _soundEmitter;

		private readonly PooledLoadedComponentContent<CompositeBreakableAnimationView> _animation;

		private readonly PooledLoadedComponentContent<CompositeBreakableAnimationView> _postAnimation;

		private readonly INow _now;

		private IDisposableContent<CompositeBreakableAnimationView> _animationDisposable;

		private IDisposableContent<CompositeBreakableAnimationView> _postAnimationDisposable;

		private readonly BreakableColliderModel _breakableColliderServerModel;

		private readonly BreakableColliderHitsModel<LocationBreakableColliderDescription> _breakableColliderHitsServerModel;

		private bool _isBroken;

		private bool _hasCollisionWithVehicle;

		private bool _isExistData;

		private bool _isStoppedUpdate;

		private long _startTime;

		public BreakableColliderViewUpdater(BreakableColliderView view, int index, BreakableColliderSetEntityModel entityModel, LocationBreakableColliderDescription description, BreakableColliderViewDescriptions breakableColliderViewDescriptions, BreakableColliderHitTypeViewDescriptions breakableColliderHitTypeViewDescriptions, ParticleSpawner particleSpawner, PingMarkerCollidersModel pingMarkerCollidersModel, SoundEmitter soundEmitter, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}

		private void Dispose()
		{
		}

		private void DisposeAnimation()
		{
		}

		private void DisposePostAnimation()
		{
		}
	}
}
