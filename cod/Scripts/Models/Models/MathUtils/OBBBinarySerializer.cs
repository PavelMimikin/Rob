using Framework.Core.BinaryStream;

namespace Models.MathUtils
{
	public static class OBBBinarySerializer
	{
		public static void WriteOBB(this IBinaryWriteStream stream0, OBB value)
		{
		}

		public static bool TryReadOBB(this IBinaryReadStream stream0, out OBB value0)
		{
			value0 = default(OBB);
			return false;
		}
	}
}
