using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Door
{
	public static class SlideDoorPartDescriptionBinarySerializer
	{
		public static void WriteSlideDoorPartDescription(this IBinaryWriteStream stream0, SlideDoorPartDescription value)
		{
		}

		public static bool TryReadSlideDoorPartDescription(this IBinaryReadStream stream0, ReadOnlyEnum<DoorBreakableColliderDescription> DoorBreakableColliderDescriptionEnum, out SlideDoorPartDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
