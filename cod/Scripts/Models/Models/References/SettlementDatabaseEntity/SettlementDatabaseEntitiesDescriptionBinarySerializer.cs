using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.DefenseBlock;
using Models.References.KinematicObject;

namespace Models.References.SettlementDatabaseEntity
{
	public static class SettlementDatabaseEntitiesDescriptionBinarySerializer
	{
		public static void WriteSettlementDatabaseEntitiesDescription(this IBinaryWriteStream stream0, SettlementDatabaseEntitiesDescription value)
		{
		}

		public static bool TryReadSettlementDatabaseEntitiesDescription(this IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerEntityDescriptionEnum, ReadOnlyEnum<LocationDefenseBlockDescription> LocationDefenseBlockDescriptionEnum, out SettlementDatabaseEntitiesDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerEntityDescriptionEnum, out Lazy<IReadOnlyDictionary<string, KinematicObjectsControllerEntityDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<LocationDefenseBlockDescription> LocationDefenseBlockDescriptionEnum, out Lazy<IReadOnlyDictionary<string, LocationDefenseBlockDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
