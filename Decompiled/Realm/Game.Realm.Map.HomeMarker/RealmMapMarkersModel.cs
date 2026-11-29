using System.Collections.Generic;
using Models.References;
using Models.References.Location;
using Models.References.Realm;

namespace Game.Realm.Map.HomeMarker;

public class RealmMapMarkersModel
{
	public readonly List<(LocationDescription locationDescription, RealmMapMarker.Location marker)> LocationMarkers;

	public readonly List<(SectorDescription sectorDescription, SettlementDescription settlementDescription, RealmMapMarker.Home marker)> HomeMarkers;
}
