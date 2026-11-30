using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Realm
{
	public static class RealmSectorsConfigBinarySerializer
	{
		public static void WriteRealmSectorsConfig(this IBinaryWriteStream stream0, RealmSectorsConfig value)
		{
		}

		public static bool TryReadRealmSectorsConfig(this IBinaryReadStream stream0, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, out RealmSectorsConfig value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, out Lazy<IReadOnlyDictionary<SectorDescription, HashSet<SectorDescription>>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
