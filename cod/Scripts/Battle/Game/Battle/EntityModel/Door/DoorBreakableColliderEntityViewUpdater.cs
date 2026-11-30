using AK.Wwise;
using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.BreakableCollider;
using Game.Battle.Entities.Door.Views;
using Game.Battle.EntityModel.BreakableColliderSet;
using Game.Global.SoundEmit;
using Models.Models.BreakableColliderHits;
using Models.Models.DoorBreakableCollider;
using Models.References.Door;

namespace Game.Battle.EntityModel.Door
{
	public class DoorBreakableColliderEntityViewUpdater : IStoppedUpdater
	{
		private readonly int _animatedGlassTime;

		private readonly DoorBreakableColliderModel _breakableColliderServerModel;

		private readonly BreakableColliderHitsModel<DoorBreakableColliderDescription> _breakableColliderHitsServerModel;

		private readonly BreakableColliderHitTypeViewDescriptions _breakableColliderHitTypeViewDescriptions;

		private readonly SoundEmitter _soundEmitter;

		private readonly BreakableColliderView _view;

		private readonly PooledLoadedComponentContent<CompositeBreakableAnimationView> _animatedGlass;

		private readonly PooledLoadedComponentContent<CompositeBreakableAnimationView> _animatedGlassFrame;

		private readonly INow _now;

		private IDisposableContent<CompositeBreakableAnimationView> _animatedGlassDisposable;

		private IDisposableContent<CompositeBreakableAnimationView> _animatedGlassFrameDisposable;

		private readonly bool _hasGlass;

		private readonly Event _breakSound;

		private bool _isBroken;

		private bool _isMoving;

		private bool _isStoppedUpdate;

		private long _startTime;

		public DoorBreakableColliderEntityViewUpdater(DoorBreakableColliderModel breakableColliderServerModel, BreakableColliderHitsModel<DoorBreakableColliderDescription> breakableColliderHitsServerModel, DoorViewDescriptions doorViewDescriptions, DoorPartView doorPartView, DoorViewDescription doorViewDescription, BreakableColliderHitTypeViewDescriptions breakableColliderHitTypeViewDescriptions, SoundEmitter soundEmitter, INow now, IRegisterDisposable registerDisposable)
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

		private void DisposeGlass()
		{
		}

		private void DisposeGlassFrame()
		{
		}
	}
}
