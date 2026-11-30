using Framework.Core.BinaryStream;

namespace Models.References.PoliceBadgeRepository
{
	public static class PoliceBadgeRepositoryConfigBinarySerializer
	{
		public static void WritePoliceBadgeRepositoryConfig(this IBinaryWriteStream stream0, PoliceBadgeRepositoryConfig value)
		{
		}

		public static bool TryReadPoliceBadgeRepositoryConfig(this IBinaryReadStream stream0, out PoliceBadgeRepositoryConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
