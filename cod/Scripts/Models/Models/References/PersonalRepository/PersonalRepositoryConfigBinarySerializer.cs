using Framework.Core.BinaryStream;

namespace Models.References.PersonalRepository
{
	public static class PersonalRepositoryConfigBinarySerializer
	{
		public static void WritePersonalRepositoryConfig(this IBinaryWriteStream stream0, PersonalRepositoryConfig value)
		{
		}

		public static bool TryReadPersonalRepositoryConfig(this IBinaryReadStream stream0, out PersonalRepositoryConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
