using System;
using Models.References.Realm;
using References.Attributes;

namespace Models.References.City;

[BinarySerializable]
public class CityConfig
{
	public int MaxSectorsCount { get; }

	public int MaxSectorSettlementsCount { get; }

	public Func<SectorDescription> CentralSectorFunc { get; }

	public SectorDescription CentralSector => null;

	public CityConfig(int maxSectorsCount, int maxSectorSettlementsCount, Func<SectorDescription> centralSectorFunc)
	{
	}

	public bool IsCentralSector(SectorDescription sector)
	{
		return false;
	}
}
