using Core.Pool;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Models.Models.CargoChargeWorkbench;
using UnityEngine;

namespace Game.Battle.SettlementBuilder
{
	public class CargoChargeWorkbenchMarkerViewUpdater : UpdaterPoolItem, IUpdater
	{
		private CargoChargeWorkbenchModel _model;

		private Markers3DModel _markers3DModel;

		private CargoChargeWorkbenchViewDescription _viewDescription;

		private MapMarkerType _markerType;

		private Marker3DIconModel _marker3DModel;

		private Vector3 _position;

		public CargoChargeWorkbenchMarkerViewUpdater Init(CargoChargeWorkbenchModel model, Markers3DModel markers3DModel, Transform parent, CargoChargeWorkbenchViewDescription viewDescription)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void DisposeMarker()
		{
		}

		private void CreateMarker(MapMarkerType markerType)
		{
		}

		private MapMarkerType GetMapMarkerType()
		{
			return MapMarkerType.Player;
		}

		void IUpdater.Update()
		{
		}
	}
}
