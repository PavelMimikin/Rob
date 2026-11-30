using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.BreakableCollider
{
	public static class LocationBreakableColliderDescriptionBinarySerializer
	{
		public static void WriteLocationBreakableColliderDescription(this IBinaryWriteStream stream0, LocationBreakableColliderDescription value)
		{
		}

		public static bool TryReadLocationBreakableColliderDescription(this IBinaryReadStream stream0, ReadOnlyEnum<BreakableColliderDescription> BreakableColliderDescriptionEnum, out LocationBreakableColliderDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
