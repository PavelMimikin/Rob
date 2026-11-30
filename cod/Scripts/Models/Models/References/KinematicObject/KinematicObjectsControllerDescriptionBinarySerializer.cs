using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.DamageZone;

namespace Models.References.KinematicObject
{
	public static class KinematicObjectsControllerDescriptionBinarySerializer
	{
		public static void WriteKinematicObjectsControllerDescription(this IBinaryWriteStream stream0, KinematicObjectsControllerDescription value)
		{
		}

		public static bool TryReadKinematicObjectsControllerDescription(this IBinaryReadStream stream0, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, out KinematicObjectsControllerDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, out Lazy<HashSet<KinematicObjectMovementStateDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
