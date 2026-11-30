using Framework.Core.BinaryStream;

namespace Models.Physics.PhysicsBodies
{
	public static class PhysicsBodyIdBinarySerializer
	{
		public static void WritePhysicsBodyId(this IBinaryWriteStream stream0, PhysicsBodyId value)
		{
		}

		public static bool TryReadPhysicsBodyId(this IBinaryReadStream stream0, out PhysicsBodyId value0)
		{
			value0 = default(PhysicsBodyId);
			return false;
		}
	}
}
