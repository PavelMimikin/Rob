using Framework.Core.BinaryStream;

namespace Models.References.Colliders
{
	public static class HullColliderDescriptionBinarySerializer
	{
		public static void WriteHullColliderDescription(this IBinaryWriteStream stream0, HullColliderDescription value)
		{
		}

		public static bool TryReadHullColliderDescription(this IBinaryReadStream stream0, out HullColliderDescription value0)
		{
			value0 = default(HullColliderDescription);
			return false;
		}
	}
}
