using Framework.Core.BinaryStream;

namespace Models.MathUtils
{
	public static class AABBBinarySerializer
	{
		public static void WriteAABB(this IBinaryWriteStream stream0, AABB value)
		{
		}

		public static bool TryReadAABB(this IBinaryReadStream stream0, out AABB value0)
		{
			value0 = default(AABB);
			return false;
		}
	}
}
