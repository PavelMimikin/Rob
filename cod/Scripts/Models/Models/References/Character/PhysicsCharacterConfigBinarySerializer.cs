using Framework.Core.BinaryStream;

namespace Models.References.Character
{
	public static class PhysicsCharacterConfigBinarySerializer
	{
		public static void WritePhysicsCharacterConfig(this IBinaryWriteStream stream0, PhysicsCharacterConfig value)
		{
		}

		public static bool TryReadPhysicsCharacterConfig(this IBinaryReadStream stream0, out PhysicsCharacterConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
