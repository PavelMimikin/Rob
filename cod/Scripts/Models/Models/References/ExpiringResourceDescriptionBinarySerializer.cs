using Framework.Core.BinaryStream;

namespace Models.References
{
	public static class ExpiringResourceDescriptionBinarySerializer
	{
		public static void WriteExpiringResourceDescription(this IBinaryWriteStream stream0, ExpiringResourceDescription value)
		{
		}

		public static bool TryReadExpiringResourceDescription(this IBinaryReadStream stream0, out ExpiringResourceDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
