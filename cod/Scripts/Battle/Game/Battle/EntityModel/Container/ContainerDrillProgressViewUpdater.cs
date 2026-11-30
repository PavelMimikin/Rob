using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Markers;
using Models.Models.Container;
using Models.Physics.PhysicsBodies;
using Models.References.Building;

namespace Game.Battle.EntityModel.Container
{
	public class ContainerDrillProgressViewUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<PhysicsBodyId> _overlapResults;

		private ContainerModel _containerModel;

		private LocationBuildingDescription _building;

		private IBattleEntitiesModel _battleEntitiesModel;

		private INow _now;

		private ProgressMarkerModel _markerModel;

		private MarkersModel _markersModel;

		private bool _isVisible;

		public ContainerDrillProgressViewUpdater Init(ContainerModel containerModel, LocationBuildingDescription building, BattleModel battleModel, ContainerEntityView view)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		private float GetProgress()
		{
			return 0f;
		}

		protected override void OnUpdate()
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

		void IStoppedUpdater.Update()
		{
		}
	}
}
