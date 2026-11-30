using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ClientCore.Models.VehiclesCollisionsModel;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.BreakableColliderSet;
using Models.Models.InVehicle;
using Models.Physics.PhysicsBodies;

namespace Game.Battle.Entities.Player.Vehicle.Updaters
{
	public class VehicleCollisionsWithBreakableCollidersModelUpdater : IUpdater
	{
		private const long _ignoreOnCollisionTime = 500L;

		private readonly IVehicleCollisionsWithBreakableCollidersModel _vehicleCollisionsWithBreakableCollidersModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly InVehicleModel _inVehicleModel;

		private readonly INow _now;

		[TupleElementNames(new string[] { "endTs", "bodyId" })]
		private readonly Queue<ValueTuple<long, PhysicsBodyId>> _currentCollisions;

		private bool _isInVehicle;

		public VehicleCollisionsWithBreakableCollidersModelUpdater(IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel, IBattleEntitiesModel battleEntitiesModel, InVehicleModel inVehicleModel, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RemoveOldCollisions()
		{
		}

		private void AddNewCollisions()
		{
		}

		private bool TryGetBreakableColliderSetEntityModel(PhysicsBodyId breakableColliderBodyId, out BreakableColliderSetEntityModel result)
		{
			result = null;
			return false;
		}

		private void Dispose()
		{
		}
	}
}
