using Framework.Core.BinaryStream;

namespace Models.References.Colliders
{
	public static class TriangleColliderDescriptionBinarySerializer
	{
		public static void WriteTriangleColliderDescription(this IBinaryWriteStream stream0, TriangleColliderDescription value)
		{
		}

		public static bool TryReadTriangleColliderDescription(this IBinaryReadStream stream0, out TriangleColliderDescription value0)
		{
			value0 = default(TriangleColliderDescription);
			return false;
		}
	}
}
