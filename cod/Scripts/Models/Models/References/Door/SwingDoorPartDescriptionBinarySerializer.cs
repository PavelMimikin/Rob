using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Door
{
	public static class SwingDoorPartDescriptionBinarySerializer
	{
		public static void WriteSwingDoorPartDescription(this IBinaryWriteStream stream0, SwingDoorPartDescription value)
		{
		}

		public static bool TryReadSwingDoorPartDescription(this IBinaryReadStream stream0, ReadOnlyEnum<DoorBreakableColliderDescription> DoorBreakableColliderDescriptionEnum, out SwingDoorPartDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
