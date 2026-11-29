using System.Collections.Concurrent;
using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Global;
using Game.Global.Clan.Model;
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

public class RealmAdditionalMarkersUpdater : IUpdater
{
	private class MarkerCollection
	{
		public readonly List<int> Members;

		public bool HasTax;

		public bool HasPlot;

		public bool HasMarker => false;
	}

	private readonly PartyModel _partyModel;

	private readonly RegionUserSettlementModel _settlementModel;

	private readonly RealmModel _realmModel;

	private readonly PublicIdModel _publicIdModel;

	private readonly RealmGridView _gridView;

	private readonly Camera _camera;

	private readonly RectTransform _rectCanvas;

	private readonly RectTransform _parent;

	private readonly IComponentInstantiateContent<RealmAdditionalMarkersView> _membersMarkerView;

	private readonly SettlementOwnersModel _settlementOwnersModel;

	private readonly ISetNow _now;

	private readonly ConcurrentBag<MarkerCollection> _markersPool;

	private readonly Dictionary<(SectorDescription sector, SettlementDescription settlement), MarkerCollection> _sectorMarkers;

	private readonly List<IDisposableContent<RealmAdditionalMarkersView>> _markersContent;

	private readonly ClanModel _clanModel;

	private readonly GameSettingsModel _gameSettings;

	private readonly StreamerModeModel _streamerModeModel;

	public RealmAdditionalMarkersUpdater(GlobalModel globalModel, RealmModel realmModel, RealmGridView gridView, Camera camera, RectTransform rectCanvas, RectTransform parent, IComponentInstantiateContent<RealmAdditionalMarkersView> membersMarkerView, IRegisterDisposable registerDisposable)
	{
	}

	public void Update()
	{
	}

	private void ClearData()
	{
	}

	private void UpdateData()
	{
	}

	private void UpdateView()
	{
	}

	private void UpdateSectorMarker(SectorDescription sector, SettlementDescription settlement, int index, out RealmAdditionalMarkersView view)
	{
		view = null;
	}

	private bool UpdateTax(RealmAdditionalMarkersView view, MarkerCollection markers)
	{
		return false;
	}

	private bool UpdatePartyMembers(RealmAdditionalMarkersView view, MarkerCollection markers)
	{
		return false;
	}

	private void UpdateSpacers(RealmAdditionalMarkersView view, MarkerCollection markers, bool hasTaxMarker, bool hasMembersMarker)
	{
	}

	private MarkerCollection GetMarkersInSettlement((SectorDescription Sector, SettlementDescription Settlement) settlementInSector)
	{
		return null;
	}
}
