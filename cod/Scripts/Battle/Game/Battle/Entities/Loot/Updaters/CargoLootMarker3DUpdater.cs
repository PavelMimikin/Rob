using System.Collections.Generic;
using ClientCore.Time;
using Core.Pool;
using Core.Updater;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using UnityEngine;

namespace Game.Battle.Entities.Loot.Updaters
{
	public class CargoLootMarker3DUpdater : UpdaterPoolItem, IUpdater
	{
		private Transform _markerParent;

		private Marker3DCargoLootTimerModel _markerModel;

		private Markers3DModel _markers3DModel;

		public CargoLootMarker3DUpdater Init(int spawnTickIndex, Transform markerParent, Markers3DModel markers3DModel, TimeModel timeModel, HashSet<Collider> colliders, long removeDelay)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
