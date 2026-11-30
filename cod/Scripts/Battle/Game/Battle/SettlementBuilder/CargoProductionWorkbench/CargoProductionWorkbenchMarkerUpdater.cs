using Core;
using Core.Updater;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Models.Models.CargoProductionWorkbench;
using UnityEngine;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench
{
	internal class CargoProductionWorkbenchMarkerUpdater : IUpdater
	{
		private readonly Markers3DModel _markers3DModel;

		private readonly CargoProductionWorkbenchModel _model;

		private readonly Marker3DCargoWorkbenchModel _workbenchMarkerModel;

		private bool _show;

		public CargoProductionWorkbenchMarkerUpdater(Markers3DModel markers3DModel, CargoProductionWorkbenchModel model, Transform parent, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void TryAddMarker(Marker3DCargoWorkbenchModel markerModel)
		{
		}

		private void TryRemoveMarker(Marker3DCargoWorkbenchModel markerModel)
		{
		}
	}
}
