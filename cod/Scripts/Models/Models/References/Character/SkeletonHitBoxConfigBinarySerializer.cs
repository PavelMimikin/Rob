using Framework.Core.BinaryStream;

namespace Models.References.Character
{
	public static class SkeletonHitBoxConfigBinarySerializer
	{
		public static void WriteSkeletonHitBoxConfig(this IBinaryWriteStream stream0, SkeletonHitBoxConfig value)
		{
		}

		public static bool TryReadSkeletonHitBoxConfig(this IBinaryReadStream stream0, out SkeletonHitBoxConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
