using Framework.Core.BinaryStream;

namespace Models.References.Character
{
	public static class TransformHitBoxDescriptionBinarySerializer
	{
		public static void WriteTransformHitBoxDescription(this IBinaryWriteStream stream0, TransformHitBoxDescription value)
		{
		}

		public static bool TryReadTransformHitBoxDescription(this IBinaryReadStream stream0, out TransformHitBoxDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
