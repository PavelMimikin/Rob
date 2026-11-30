using System;
using System.Runtime.CompilerServices;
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

namespace Game.Battle.UiUpdater
{
	public class PlotMarkerViewUpdater : IUpdater
	{
		private enum PlotBelonging
		{
			Self = 0,
			Other = 1
		}

		private enum PlotOwnerBelonging
		{
			Neutral = 0,
			Party = 1,
			Clan = 2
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

		[TupleElementNames(new string[] { null, null, "index" })]
		private ValueTuple<PlotBelonging, PlotOwnerBelonging, int> _plotInfo;

		public PlotMarkerViewUpdater(PlotSlotModel plotSlotModel, GlobalModel globalModel, BattleScreenContent content, Vector3 position, BattleModel battleModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private IBuildingMapMarkerModel CreatePlotMarker([TupleElementNames(new string[] { null, null, "index" })] ValueTuple<PlotBelonging, PlotOwnerBelonging, int> plotInfo)
		{
			return null;
		}

		private ValueTuple<PlotBelonging, PlotOwnerBelonging, int> GetPlotInfo()
		{
			return default(ValueTuple<PlotBelonging, PlotOwnerBelonging, int>);
		}

		private void Dispose()
		{
		}
	}
}
