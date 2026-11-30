using System.Collections.Generic;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Vehicles.Models;
using Game.Global.Party;
using Game.Global.Tutorial;
using Models.Models.VehicleOwner;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class VehicleMarkerUpdater : IUpdater
	{
		private const long _markerSpawnDelay = 200L;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly MarkersModel _markersModel;

		private readonly INow _now;

		private readonly VehicleOwnersModel _vehicleOwnersModel;

		private readonly VehicleClientModel _vehicleClientModel;

		private readonly VehicleOwnerModel _ownerModel;

		private readonly PartyModel _partyModel;

		private readonly TutorialModel _tutorialModel;

		private readonly MarkerViewDescriptions _markerViewDescriptions;

		private readonly HashSet<Collider> _targetColliders;

		private readonly Marker _markerType;

		private PartyFirstLookMarkerModel _markerModel;

		private bool _isActive;

		private int _partyIndex;

		private long _lastSpawnTs;

		private long _spawnStartTs;

		private int _spawnedEntityId;

		public VehicleMarkerUpdater(BattleModel battleModel, VehicleClientModel vehicleClientModel, VehicleOwnerModel ownerModel, PartyModel partyModel, TutorialModel tutorialModel, MarkerViewDescriptions markerViewDescriptions, HashSet<Collider> targetColliders, Marker markerType, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void CreateMarker(Vector3 position, int partyIndex, long startTs)
		{
		}

		private void RemoveMarker(bool forceRemove)
		{
		}
	}
}
