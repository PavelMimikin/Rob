using Framework.Core.BinaryStream;

namespace Models.References.Door
{
	public static class DoorOpenDirectionBinarySerializer
	{
		public static void WriteDoorOpenDirection(this IBinaryWriteStream stream, DoorOpenDirection value)
		{
		}

		public static bool TryReadDoorOpenDirection(this IBinaryReadStream stream, out DoorOpenDirection value)
		{
			value = default(DoorOpenDirection);
			return false;
		}
	}
}
