using System;
using System.Collections.Generic;
using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class RealmSectorsConfig
{
	public Lazy<IReadOnlyDictionary<SectorDescription, HashSet<SectorDescription>>> SectorsLazy { get; }

	public IReadOnlyDictionary<SectorDescription, HashSet<SectorDescription>> Sectors => null;

	public RealmSectorsConfig(Lazy<IReadOnlyDictionary<SectorDescription, HashSet<SectorDescription>>> sectorsLazy)
	{
	}

	public IEnumerable<SectorDescription> GetConnectedSectors(SectorDescription sector)
	{
		return null;
	}

	public bool IsConnected(SectorDescription first, SectorDescription second)
	{
		return false;
	}
}
