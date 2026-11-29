using System;
using System.Collections.Generic;
using Models.References.Location;
using Models.References.SettlementBuilding;
using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class SectorParams
{
	public Func<TierDescription> TierFunc { get; }

	public TierDescription Tier => null;

	public bool IsEnabled { get; }

	public float BuyerSectorModifier { get; }

	public Lazy<IReadOnlyDictionary<SettlementDescription, LocationDescription>> LocationsLazy { get; }

	public IReadOnlyDictionary<SettlementDescription, LocationDescription> Locations => null;

	public Lazy<IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingDescription>>> BuildingsLazy { get; }

	public IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingDescription>> Buildings => null;

	public SectorParams(Func<TierDescription> tierFunc, bool isEnabled, float buyerSectorModifier, Lazy<IReadOnlyDictionary<SettlementDescription, LocationDescription>> locationsLazy, Lazy<IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingDescription>>> buildingsLazy)
	{
	}
}
