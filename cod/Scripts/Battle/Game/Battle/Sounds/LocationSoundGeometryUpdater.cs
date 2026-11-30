using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.Entities.Player.Camera;
using Game.Locations;
using Models.References.Location;
using Models.RegularGrid;
using UnityEngine;

namespace Game.Battle.Sounds
{
	public class LocationSoundGeometryUpdater : IUpdater
	{
		private const int _regularGridCellSize = 50;

		private const int _regularGridEnableRadius = 100;

		private const int _regularGridDisableRadius = 150;

		private const int _roomToneRegularGridCellSize = 30;

		private const int _roomToneRegularGridRadius = 45;

		private const int _maxPendingPerFrame = 2;

		private readonly LocationSoundsModel _locationSoundsModel;

		private readonly BattleCameraModel _cameraModel;

		private readonly Models.RegularGrid.RegularGrid _enableRegularGrid;

		private readonly Models.RegularGrid.RegularGrid _disableRegularGrid;

		private readonly Models.RegularGrid.RegularGrid _roomToneRegularGrid;

		private readonly IUpdater[] _regularGridUpdater;

		private readonly Dictionary<AkRoom, List<int>> _roomGridIds;

		private readonly Dictionary<AkRoomPortal, int> _portalGridIds;

		private readonly Dictionary<AkRoom, int> _roomCollisionIds;

		private readonly Dictionary<AkRoom, List<int>> _roomToneGridIds;

		private readonly Dictionary<int, AkRoom> _roomByToneGridIds;

		private readonly Dictionary<AkRoom, int> _roomToneCellsCount;

		private readonly Dictionary<int, MonoBehaviour> _geometryComponentByGridIds;

		private readonly Dictionary<MonoBehaviour, Bounds> _geometryComponentBounds;

		private readonly Dictionary<MonoBehaviour, int> _geometryComponentActiveCells;

		private readonly HashSet<MonoBehaviour> _geometryComponentsToEnable;

		private readonly List<MonoBehaviour> _roomsToEnable;

		private readonly List<MonoBehaviour> _portalsToEnable;

		private readonly List<MonoBehaviour> _roomsToDisable;

		private readonly List<MonoBehaviour> _portalsToDisable;

		private readonly bool _hasAvx2;

		private int _id;

		public LocationSoundGeometryUpdater(LocationSoundsModel locationSoundsModel, LocationDescription locationDescription, IBattleEntitiesModel battleEntitiesModel, BattleCameraModel cameraModel, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RemoveObjects()
		{
		}

		private void RemoveRoom(AkRoom removingRoom)
		{
		}

		private void RemovePortal(AkRoomPortal removingPortal)
		{
		}

		private void RemoveFromRegularGrids(int id)
		{
		}

		private void CreateObjects()
		{
		}

		private void CreateRoom(AkRoom incomingRoom)
		{
		}

		private void CreatePortal(AkRoomPortal incomingPortal)
		{
		}

		private List<int> AddToGeometryRegularGrids(MonoBehaviour component, Bounds bounds)
		{
			return null;
		}

		private List<int> AddToRoomToneRegularGrid(AkRoom room, Bounds bounds)
		{
			return null;
		}

		private void OnStartEnableElement(int id)
		{
		}

		private void OnStartDisableElement(int id)
		{
		}

		private void OnStopDisableElement(int id)
		{
		}

		private void OnStartRoomTone(int id)
		{
		}

		private void OnStopRoomTone(int id)
		{
		}

		private void SetTargetState(MonoBehaviour component, bool isEnabled)
		{
		}

		private void UpdateObjects()
		{
		}

		private void EnableGeometry(List<MonoBehaviour> geometryComponents, ref int budget)
		{
		}

		private int GetNearestPendingIndex(List<MonoBehaviour> geometryComponents, Vector3 position)
		{
			return 0;
		}

		private void DisableGeometry(List<MonoBehaviour> pending, ref int budget)
		{
		}

		private void Dispose()
		{
		}
	}
}
