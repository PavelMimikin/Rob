using Framework.Core.BinaryStream;

namespace Models.References.BreakableCollider
{
	public static class BreakableColliderDescriptionBinarySerializer
	{
		public static void WriteBreakableColliderDescription(this IBinaryWriteStream stream0, BreakableColliderDescription value)
		{
		}

		public static bool TryReadBreakableColliderDescription(this IBinaryReadStream stream0, out BreakableColliderDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
