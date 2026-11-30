using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.ContactType;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.EntityModel.Helicopter.Models;
using Models.Models.Helicopter;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;
using UnityEngine;

namespace Game.Battle.Entities.Helicopter.Updaters
{
	public class HelicopterVfxUpdater : IUpdater
	{
		private readonly HelicopterEngineClientModel _helicopterEngineClientModel;

		private readonly HelicopterModel _helicopterModel;

		private readonly HelicopterViewDescriptions _helicopterViewDescriptions;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly RaycastModel _raycastModel;

		private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions;

		private readonly Transform _landingEffectPoint;

		private IDisposableContent<ParticleSystem> _vfx;

		private byte _lastSurfaceType;

		public HelicopterVfxUpdater(HelicopterEngineClientModel helicopterEngineClientModel, HelicopterModel helicopterModel, HelicopterViewDescriptions helicopterViewDescriptions, Transform landingEffectPoint, PhysicsSceneModel physicsSceneModel, RaycastModel raycastModel, SurfaceTypeViewDescriptions surfaceTypeViewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
