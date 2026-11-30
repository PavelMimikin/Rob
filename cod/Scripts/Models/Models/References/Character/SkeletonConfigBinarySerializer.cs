using Framework.Core.BinaryStream;

namespace Models.References.Character
{
	public static class SkeletonConfigBinarySerializer
	{
		public static void WriteSkeletonConfig(this IBinaryWriteStream stream0, SkeletonConfig value)
		{
		}

		public static bool TryReadSkeletonConfig(this IBinaryReadStream stream0, out SkeletonConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
