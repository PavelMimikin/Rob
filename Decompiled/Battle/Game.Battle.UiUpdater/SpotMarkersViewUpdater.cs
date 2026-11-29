using System.Collections.Generic;
using Core.Updater;
using Game.Battle.Map;
using Game.Global;
using Models.Models.PlotSlot;
using Models.Models.Settlement;
using Models.References;
using Models.References.Location;

namespace Game.Battle.UiUpdater;

public class SpotMarkersViewUpdater : IUpdater
{
	private readonly GlobalModel _globalModel;

	private readonly BattleModel _battleModel;

	private readonly SettlementModel _settlementModel;

	private readonly BattleScreenContent _battleScreenContent;

	private readonly IReadOnlyList<LocationPlotSpotsPreset> _plotSpotsPresets;

	private List<(int index, IMapMarkerModel model)> _freeSpotMapMarkerModels;

	private List<(int index, IMapMarkerModel model)> _freeSpotFlagMapMarkerModels;

	private List<(int index, IMapMarkerModel model)> _freeSpotInactiveMapMarkerModels;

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

	private void ClearSpotMarkers(List<(int index, IMapMarkerModel model)> mapMarkerModels, HashSet<int> mapMarkerIndexes)
	{
	}

	private void ClearAllSpotMarkers(List<(int index, IMapMarkerModel model)> mapMarkerModels, HashSet<int> mapMarkerIndexes)
	{
	}

	private void AddSpotMarkers(List<(int index, IMapMarkerModel model)> mapMarkerModels, HashSet<int> mapMarkerIndexes)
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
