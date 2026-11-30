using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Realm
{
	public static class SectorNeighboursParamsBinarySerializer
	{
		public static void WriteSectorNeighboursParams(this IBinaryWriteStream stream0, SectorNeighboursParams value)
		{
		}

		public static bool TryReadSectorNeighboursParams(this IBinaryReadStream stream0, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, out SectorNeighboursParams value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, out Lazy<IReadOnlyList<SectorDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
