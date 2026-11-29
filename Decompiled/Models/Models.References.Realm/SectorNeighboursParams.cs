using System;
using System.Collections.Generic;
using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class SectorNeighboursParams
{
	public Lazy<IReadOnlyList<SectorDescription>> NeighboursLazy { get; }

	public IReadOnlyList<SectorDescription> Neighbours => null;

	public SectorNeighboursParams(Lazy<IReadOnlyList<SectorDescription>> neighboursLazy)
	{
	}
}
