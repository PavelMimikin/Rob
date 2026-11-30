using Framework.Core.BinaryStream;

namespace Models.Physics.Types
{
	public static class PhysicsBodyIdTypeBinarySerializer
	{
		public static void WritePhysicsBodyIdType(this IBinaryWriteStream stream, PhysicsBodyIdType value)
		{
		}

		public static bool TryReadPhysicsBodyIdType(this IBinaryReadStream stream, out PhysicsBodyIdType value)
		{
			value = default(PhysicsBodyIdType);
			return false;
		}
	}
}
