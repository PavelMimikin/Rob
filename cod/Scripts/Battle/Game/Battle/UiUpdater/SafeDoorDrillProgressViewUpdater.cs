using System.Collections.Generic;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.SafeDoor;
using Game.Battle.Markers;
using Models.Models.SafeDoor;
using Models.Physics.PhysicsBodies;
using Models.References.Building;
using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class SafeDoorDrillProgressViewUpdater : IStoppedUpdater
	{
		private readonly SafeDoorModel _safeDoorModel;

		private readonly LocationBuildingDescription _building;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly List<PhysicsBodyId> _overlapResults;

		private readonly ProgressMarkerModel _markerModel;

		private readonly MarkersModel _markersModel;

		private readonly SafeDoorViewDescription _safeDoorViewDescription;

		private bool _isVisible;

		private bool _isUnlockInProcess;

		private long _extendUnlockEndTs;

		public SafeDoorDrillProgressViewUpdater(SafeDoorModel safeDoorModel, LocationBuildingDescription building, BattleModel battleModel, Vector3 worldPosition, IRegisterDisposable registerDisposable, BattleScreenContent battleScreenContent)
		{
		}

		private float GetProgress()
		{
			return 0f;
		}

		public void Update()
		{
		}

		private void UpdateVisible(bool isVisible)
		{
		}

		public void Stop()
		{
		}

		private bool IsPlayerInBuilding(PhysicsBodyId playerBodyId)
		{
			return false;
		}
	}
}
