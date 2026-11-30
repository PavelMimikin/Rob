using Framework.Core.BinaryStream;

namespace Models.References.Colliders
{
	public static class CapsuleColliderDescriptionBinarySerializer
	{
		public static void WriteCapsuleColliderDescription(this IBinaryWriteStream stream0, CapsuleColliderDescription value)
		{
		}

		public static bool TryReadCapsuleColliderDescription(this IBinaryReadStream stream0, out CapsuleColliderDescription value0)
		{
			value0 = default(CapsuleColliderDescription);
			return false;
		}
	}
}
