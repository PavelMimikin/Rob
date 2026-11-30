using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.BreakableCollider;

namespace Models.References.Door
{
	public static class DoorDescriptionBinarySerializer
	{
		public static void WriteDoorDescription(this IBinaryWriteStream stream0, DoorDescription value)
		{
		}

		public static bool TryReadDoorDescription(this IBinaryReadStream stream0, ReadOnlyEnum<BreakableColliderDescription> BreakableColliderDescriptionEnum, out DoorDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
