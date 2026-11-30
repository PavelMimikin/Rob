using Framework.Core.BinaryStream;

namespace Models.References.Safe
{
	public static class CloseSafeDoorConfigBinarySerializer
	{
		public static void WriteCloseSafeDoorConfig(this IBinaryWriteStream stream0, CloseSafeDoorConfig value)
		{
		}

		public static bool TryReadCloseSafeDoorConfig(this IBinaryReadStream stream0, out CloseSafeDoorConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
