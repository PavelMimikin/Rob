using Framework.Core.BinaryStream;

namespace Models.References.Physics
{
	public static class PhysicsMaterialConfigBinarySerializer
	{
		public static void WritePhysicsMaterialConfig(this IBinaryWriteStream stream0, PhysicsMaterialConfig value)
		{
		}

		public static bool TryReadPhysicsMaterialConfig(this IBinaryReadStream stream0, out PhysicsMaterialConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
