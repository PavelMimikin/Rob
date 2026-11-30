using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.BreakableCollider;

namespace Models.References.Door
{
	public static class DoorBreakableColliderDescriptionBinarySerializer
	{
		public static void WriteDoorBreakableColliderDescription(this IBinaryWriteStream stream0, DoorBreakableColliderDescription value)
		{
		}

		public static bool TryReadDoorBreakableColliderDescription(this IBinaryReadStream stream0, ReadOnlyEnum<BreakableColliderDescription> BreakableColliderDescriptionEnum, out DoorBreakableColliderDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
