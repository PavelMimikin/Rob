using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Locations;
using Models.Models.PlotSlot;
using Models.References;
using Models.References.Builder;

namespace Game.Battle.Entities.Plot.Builder
{
	public class PlotCarveTerrainViewUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly PlotSlotModel _plotSlotModel;

		private readonly Dictionary<PlotConstructionSlotDescription, IReadOnlyList<TerrainCarveZoneDescription>> _wholePlotCarveZones;

		private readonly PlotBuildingsChangedModel _buildingsChangedModel;

		private IRegisterDisposable _registerDisposable;

		private IRegisterDisposable _rdMesh;

		private IRegisterDisposable _rdLodMesh;

		private LocationPlotSpotView _dirtyPlotSpotView;

		public PlotCarveTerrainViewUpdater(BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, PlotSlotModel plotSlotModel, Dictionary<PlotConstructionSlotDescription, IReadOnlyList<TerrainCarveZoneDescription>> wholePlotCarveZones, IRegisterDisposable disposable, PlotBuildingsChangedModel buildingsChangedModel)
		{
		}

		public void Update()
		{
		}

		private bool CanInitializeTerrain()
		{
			return false;
		}
	}
}
