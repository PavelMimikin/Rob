using System;
using System.Collections.Generic;
using Models.References.Location;
using Models.References.SettlementBuilding;
using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class SectorWithParams
{
	public Func<SectorDescription> SectorFunc { get; }

	public SectorDescription Sector => null;

	public SectorParams SectorParams { get; }

	public SectorWithParams(Func<SectorDescription> sectorFunc, SectorParams sectorParams)
	{
	}

	public static SectorWithParams New(SectorDescription sector, TierDescription tier, bool isEnabled, float buyerSectorModifier, IReadOnlyDictionary<SettlementDescription, LocationDescription> locations, IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingDescription>> buildings)
	{
		return null;
	}
}
