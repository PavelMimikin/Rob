using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References;
using Models.References.Location;
using Models.References.Realm;

namespace Game.Realm.Map.HomeMarker
{
	public class RealmMapMarkersModel
	{
		[TupleElementNames(new string[] { "locationDescription", "marker" })]
		public readonly List<ValueTuple<LocationDescription, RealmMapMarker.Location>> LocationMarkers;

		[TupleElementNames(new string[] { "sectorDescription", "settlementDescription", "marker" })]
		public readonly List<ValueTuple<SectorDescription, SettlementDescription, RealmMapMarker.Home>> HomeMarkers;
	}
}
