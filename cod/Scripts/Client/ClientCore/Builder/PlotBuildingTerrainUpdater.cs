using System;
using System.Collections.Generic;
using System.Numerics;
using ClientCore.Utils;
using Models.Models.LocationPlotSpots;
using Models.Models.PhysicsScene;
using Models.Models.PlotSlot;
using Models.References;

namespace ClientCore.Builder
{
	public class PlotBuildingTerrainUpdater<TModel, TValue> : IClientUpdater where TModel : class where TValue : class
	{
		private readonly TModel _model;

		private readonly Vector3 _slotPosition;

		private readonly Quaternion _slotOrientation;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PlotSlotModel _plotSlotModel;

		private readonly LocationPlotSpotsModel _locationPlotSpotsModel;

		private readonly Func<TModel, TValue> _getValueFunc;

		private readonly Func<TValue, IReadOnlyList<TerrainCarveZoneDescription>> _terrainCarveZonesFunc;

		private TValue _oldValue;

		private int _spotIndex;

		public PlotBuildingTerrainUpdater(TModel model, Vector3 slotPosition, Quaternion slotOrientation, PhysicsSceneModel physicsSceneModel, PlotSlotModel plotSlotModel, LocationPlotSpotsModel locationPlotSpotsModel, Func<TModel, TValue> getValueFunc, Func<TValue, IReadOnlyList<TerrainCarveZoneDescription>> terrainCarveZonesFunc)
		{
		}

		public void Update()
		{
		}

		private void Remove()
		{
		}

		private void Add(int spotIndex, TValue description)
		{
		}
	}
}
