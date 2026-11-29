using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Global;
using Game.Global.Clan.Model;
using Game.Global.Party;
using Game.Locations.BuildingDifficulty;
using Models.Models.PlotSlot;
using UnityEngine;

namespace Game.Battle.UiUpdater;

public class PlotMarkerViewUpdater : IUpdater
{
	private enum PlotBelonging
	{
		Self,
		Other
	}

	private enum PlotOwnerBelonging
	{
		Neutral,
		Party,
		Clan
	}

	private readonly PlotSlotModel _plotSlotModel;

	private readonly GlobalModel _globalModel;

	private readonly BattleScreenContent _content;

	private readonly Vector3 _position;

	private readonly MapBuildingsModel _mapBuildingsModel;

	private readonly MapMarkersModel _mapMarkersModel;

	private readonly MarkersModel _markersModel;

	private readonly PartyModel _partyModel;

	private readonly ClanModel _clanModel;

	private readonly BuildingOwner _plotOwner;

	private IBuildingMapMarkerModel _mapMarkerModel;

	private IMarkerModel _partyMarkerModel;

	private (PlotBelonging, PlotOwnerBelonging, int index) _plotInfo;

	public PlotMarkerViewUpdater(PlotSlotModel plotSlotModel, GlobalModel globalModel, BattleScreenContent content, Vector3 position, BattleModel battleModel, IRegisterDisposable registerDisposable)
	{
	}

	public void Update()
	{
	}

	private IBuildingMapMarkerModel CreatePlotMarker((PlotBelonging, PlotOwnerBelonging, int index) plotInfo)
	{
		return null;
	}

	private (PlotBelonging, PlotOwnerBelonging, int) GetPlotInfo()
	{
		return default;
	}

	private void Dispose()
	{
	}
}
