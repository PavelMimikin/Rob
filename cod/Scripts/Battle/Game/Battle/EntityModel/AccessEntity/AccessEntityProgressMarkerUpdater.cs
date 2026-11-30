using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Markers;
using Models.Models.AccessEntity;
using Models.References.Building;
using UnityEngine;

namespace Game.Battle.EntityModel.AccessEntity
{
	public class AccessEntityProgressMarkerUpdater : IStoppedUpdater
	{
		private readonly AccessEntityModel _accessEntityModel;

		private readonly LocationBuildingDescription _building;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly ProgressMarkerModel _markerModel;

		private readonly MarkersModel _markersModel;

		private bool _isVisible;

		public AccessEntityProgressMarkerUpdater(AccessEntityModel accessEntityModel, AccessEntityViewDescription viewDescription, Vector3 markerPosition, LocationBuildingDescription building, BattleModel battleModel, INow now, IRegisterDisposable registerDisposable)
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
	}
}
