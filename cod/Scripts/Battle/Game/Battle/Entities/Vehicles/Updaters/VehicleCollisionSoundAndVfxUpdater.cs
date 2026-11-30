using System.Collections.Generic;
using AK.Wwise;
using ClientCore.Models.VehiclesCollisionsModel;
using Content;
using Core.Updater;
using Game.Battle.ContactType;
using Game.Battle.ParticleUtility;
using Models.Physics.PhysicsBodies;
using Models.References.Location;
using UnityEngine;

namespace Game.Battle.Entities.Vehicles.Updaters
{
	public class VehicleCollisionSoundAndVfxUpdater : IUpdater
	{
		private readonly PhysicsBodyId _vehicleBodyId;

		private readonly IVehiclesCollisionsModel _vehiclesCollisionModel;

		private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions;

		private readonly ParticleSpawner _particleSpawner;

		private readonly GameObject _soundEmitter;

		private HashSet<byte> _lastContacts;

		private HashSet<byte> _currentContacts;

		public VehicleCollisionSoundAndVfxUpdater(PhysicsBodyId vehicleBodyId, IVehiclesCollisionsModel vehiclesCollisionModel, BattleScreenContent battleScreenContent, GameObject soundEmitter, LocationDescription locationDescription)
		{
		}

		public void Update()
		{
		}

		private void PlayVfx(IComponentInstantiateContent<ParticleSystem> pool, Vector3 position, Vector3 normal)
		{
		}

		private void PlaySound(Event soundEvent)
		{
		}
	}
}
