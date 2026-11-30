using Framework.Core.BinaryStream;

namespace Models.References.Door
{
	public static class DoorColliderDescriptionBinarySerializer
	{
		public static void WriteDoorColliderDescription(this IBinaryWriteStream stream0, DoorColliderDescription value)
		{
		}

		public static bool TryReadDoorColliderDescription(this IBinaryReadStream stream0, out DoorColliderDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
