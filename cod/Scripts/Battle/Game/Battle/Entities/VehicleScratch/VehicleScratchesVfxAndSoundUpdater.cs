using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AK.Wwise;
using ClientCore.Models.VehiclesCollisionsModel;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.ContactType;
using Models.Physics.PhysicsBodies;
using UnityEngine;

namespace Game.Battle.Entities.VehicleScratch
{
	public class VehicleScratchesVfxAndSoundUpdater : IUpdater
	{
		private class EventComparer : IEqualityComparer<Event>
		{
			public bool Equals(Event x, Event y)
			{
				return false;
			}

			public int GetHashCode(Event obj)
			{
				return 0;
			}
		}

		private const float _thresholdSqr = 0.04f;

		private readonly PhysicsBodyId _vehicleBodyId;

		private readonly IVehiclesCollisionsModel _vehiclesCollisionModel;

		private readonly VehicleScratch[] _vehicleScratches;

		private readonly Dictionary<Event, int> _surfaceScratchSounds;

		private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions;

		private readonly GameObject _soundEmitter;

		private readonly EventComparer _comparer;

		private readonly INow _now;

		public VehicleScratchesVfxAndSoundUpdater(PhysicsBodyId vehicleBodyId, IVehiclesCollisionsModel vehiclesCollisionModel, SurfaceTypeViewDescriptions surfaceTypeViewDescriptions, GameObject soundEmitter, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateScratchData(long now)
		{
		}

		private bool CheckScratchContactExists([In][IsReadOnly] ref Vector3 localPosition, out int index)
		{
			index = default(int);
			return false;
		}

		private void UpdateVfxAndSound(long now)
		{
		}

		private void Dispose(ref VehicleScratch vehicleScratch)
		{
		}

		private void TryDisposeSound(ref VehicleScratch vehicleScratch)
		{
		}

		private void TryDisposeVfx(ref VehicleScratch vehicleScratch)
		{
		}
	}
}
