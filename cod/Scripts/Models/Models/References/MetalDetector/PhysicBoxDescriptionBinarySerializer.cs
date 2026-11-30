using Framework.Core.BinaryStream;

namespace Models.References.MetalDetector
{
	public static class PhysicBoxDescriptionBinarySerializer
	{
		public static void WritePhysicBoxDescription(this IBinaryWriteStream stream0, PhysicBoxDescription value)
		{
		}

		public static bool TryReadPhysicBoxDescription(this IBinaryReadStream stream0, out PhysicBoxDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
