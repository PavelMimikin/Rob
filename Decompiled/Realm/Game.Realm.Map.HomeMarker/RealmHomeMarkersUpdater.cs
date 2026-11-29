using System.Collections.Generic;
using Content;
using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Party;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Realm.Sectors;
using Models.Models.PublicId;
using Models.Models.RegionUserSettlement;
using Models.References;
using Models.References.Realm;
using UnityEngine;

namespace Game.Realm.Map.HomeMarker;

public class RealmHomeMarkersUpdater : IUpdater
{
	private readonly RegionUserSettlementModel _settlementModel;

	private readonly PartyModel _partyModel;

	private readonly RealmModel _realmModel;

	private readonly RealmMapMarkersModel _markersModel;

	private readonly PublicIdModel _publicIdModel;

	private readonly GameSettingsModel _gameSettings;

	private readonly StreamerModeModel _streamerModeModel;

	private readonly RealmGridView _gridView;

	private readonly Transform _markersParent;

	private readonly IComponentInstantiateContent<RealmHomeMarkerView> _homeMarkerView;

	private readonly List<IUpdater> _selectUpdaters;

	private readonly Dictionary<(SectorDescription sectorDescription, SettlementDescription settlementDescription), (bool hasPlayerHome, List<int> members)> _markersData;

	private readonly HashSet<(SectorDescription sectorDescription, SettlementDescription settlementDescription)> _unusedMarkers;

	public RealmHomeMarkersUpdater(GlobalModel globalModel, RealmModel realmModel, RealmGridView gridView, Transform markersParent, IComponentInstantiateContent<RealmHomeMarkerView> homeMarkerView, IRegisterDisposable registerDisposable)
	{
	}

	public void Update()
	{
	}

	private void UpdateData()
	{
	}

	private void UpdateView()
	{
	}

	private RealmHomeMarkerView GetMarkerView(SectorDescription sectorDescription, SettlementDescription settlementDescription, int markerIndex)
	{
		return null;
	}

	private void AddSelectUpdater(int markerIndex, RealmHomeMarkerView markerView)
	{
	}

	private void OnSelect(int markerIndex)
	{
	}

	private void Dispose()
	{
	}
}
