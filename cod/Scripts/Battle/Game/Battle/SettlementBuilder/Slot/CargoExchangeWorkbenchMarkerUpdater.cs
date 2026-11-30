using Core;
using Core.Updater;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Models.Models.CargoExchangeWorkbenchSlot;
using UnityEngine;

namespace Game.Battle.SettlementBuilder.Slot
{
	public class CargoExchangeWorkbenchMarkerUpdater : IUpdater
	{
		private readonly Markers3DModel _markers3DModel;

		private readonly CargoExchangeWorkbenchSlotModel _model;

		private readonly Marker3DCargoWorkbenchModel _workbenchMarkerModel;

		private bool _show;

		public CargoExchangeWorkbenchMarkerUpdater(Markers3DModel markers3DModel, CargoExchangeWorkbenchSlotModel model, Transform parent, IRegisterDisposable disposable)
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
