using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Door
{
	public static class DoorPartDescriptionBinarySerializer
	{
		public static void WriteDoorPartDescription(this IBinaryWriteStream stream0, DoorPartDescription value)
		{
		}

		public static bool TryReadDoorPartDescription(this IBinaryReadStream stream0, ReadOnlyEnum<DoorBreakableColliderDescription> DoorBreakableColliderDescriptionEnum, out DoorPartDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<DoorBreakableColliderDescription> DoorBreakableColliderDescriptionEnum, out Lazy<IReadOnlyList<DoorBreakableColliderDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
