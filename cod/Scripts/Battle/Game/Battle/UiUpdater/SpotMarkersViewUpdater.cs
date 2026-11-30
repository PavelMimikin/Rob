using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.Map;
using Game.Global;
using Models.Models.PlotSlot;
using Models.Models.Settlement;
using Models.References;
using Models.References.Location;

namespace Game.Battle.UiUpdater
{
	public class SpotMarkersViewUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly SettlementModel _settlementModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly IReadOnlyList<LocationPlotSpotsPreset> _plotSpotsPresets;

		[TupleElementNames(new string[] { "index", "model" })]
		private List<ValueTuple<int, IMapMarkerModel>> _freeSpotMapMarkerModels;

		[TupleElementNames(new string[] { "index", "model" })]
		private List<ValueTuple<int, IMapMarkerModel>> _freeSpotFlagMapMarkerModels;

		[TupleElementNames(new string[] { "index", "model" })]
		private List<ValueTuple<int, IMapMarkerModel>> _freeSpotInactiveMapMarkerModels;

		private readonly HashSet<int> _addedFreeSpotMapMarkerIndexes;

		private readonly HashSet<int> _addedFreeSpotFlagMapMarkerIndexes;

		private readonly HashSet<int> _addedFreeSpotInactiveMapMarkerIndexes;

		private bool _isInitSports;

		private readonly IReadOnlyDictionary<PlotSlotDescription, PlotSlotModel> _plotSlot;

		public SpotMarkersViewUpdater(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, IReadOnlyList<LocationPlotSpotsPreset> plotSpotsPresets)
		{
		}

		public void Update()
		{
		}

		private void ClearSpotMarkers([TupleElementNames(new string[] { "index", "model" })] List<ValueTuple<int, IMapMarkerModel>> mapMarkerModels, HashSet<int> mapMarkerIndexes)
		{
		}

		private void ClearAllSpotMarkers([TupleElementNames(new string[] { "index", "model" })] List<ValueTuple<int, IMapMarkerModel>> mapMarkerModels, HashSet<int> mapMarkerIndexes)
		{
		}

		private void AddSpotMarkers([TupleElementNames(new string[] { "index", "model" })] List<ValueTuple<int, IMapMarkerModel>> mapMarkerModels, HashSet<int> mapMarkerIndexes)
		{
		}

		private bool IsShowFreeSpotMarkers()
		{
			return false;
		}

		private bool IsShowFreeSpotInactiveMarkers()
		{
			return false;
		}

		private bool IsFullSettlement()
		{
			return false;
		}

		private bool IsActiveBuildingMapMarker(int index)
		{
			return false;
		}

		private void InitSpotMarkersData()
		{
		}
	}
}
