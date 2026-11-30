using Core.Pool;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Models.Models;
using UnityEngine;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchSlotMarkerUpdater : UpdaterPoolItem, IUpdater
	{
		private ICargoWorkbenchSlotModel _slotModel;

		private Marker3DCargoWorkbenchModel _workbenchMarkerModel;

		private Markers3DModel _markers3DModel;

		public CargoOpenWorkbenchSlotMarkerUpdater Init(ICargoWorkbenchSlotModel slotModel, Markers3DModel markers3DModel, Transform parent, MapMarkerType type)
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
