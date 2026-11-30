using System;
using System.Collections.Generic;
using Core.Updater;
using Models.Models.PlotSlot;
using Models.References;
using Models.References.Builder;

namespace Game.Battle.Entities.Plot.Builder
{
	public class PlotBuildingTerrainViewUpdater<TModel, TValue> : IUpdater where TModel : class where TValue : class
	{
		private readonly PlotConstructionSlotDescription _plotConstructionSlotDescription;

		private readonly TModel _model;

		private readonly Func<TValue, IReadOnlyList<TerrainCarveZoneDescription>> _carveZonesFunc;

		private readonly Dictionary<PlotConstructionSlotDescription, IReadOnlyList<TerrainCarveZoneDescription>> _wholePlotCarveZones;

		private readonly PlotBuildingsChangedModel _changedModel;

		private readonly Func<bool> _isViewGenerated;

		private readonly PlotSlotModel _plotSlotModel;

		private readonly Func<TModel, TValue> _getValueFunc;

		private TValue _oldValue;

		private int _spotIndex;

		public PlotBuildingTerrainViewUpdater(PlotConstructionSlotDescription plotConstructionSlotDescription, TModel model, PlotSlotModel plotSlotModel, Func<TModel, TValue> getValueFunc, Func<TValue, IReadOnlyList<TerrainCarveZoneDescription>> carveZonesFunc, Dictionary<PlotConstructionSlotDescription, IReadOnlyList<TerrainCarveZoneDescription>> wholePlotCarveZones, PlotBuildingsChangedModel changedModel, Func<bool> isViewGenerated)
		{
		}

		public void Update()
		{
		}
	}
}
