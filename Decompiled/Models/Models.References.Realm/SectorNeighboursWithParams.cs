using System;
using System.Collections.Generic;
using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class SectorNeighboursWithParams
{
	public Func<SectorDescription> SectorFunc { get; }

	public SectorDescription Sector => null;

	public SectorNeighboursParams SectorNeighboursParams { get; }

	public SectorNeighboursWithParams(Func<SectorDescription> sectorFunc, SectorNeighboursParams sectorNeighboursParams)
	{
	}

	public static SectorNeighboursWithParams New(SectorDescription sector, IReadOnlyList<SectorDescription> neighbours)
	{
		return null;
	}
}
