using Framework.Core.BinaryStream;

namespace Models.References.Arrest
{
	public static class ArrestConfigBinarySerializer
	{
		public static void WriteArrestConfig(this IBinaryWriteStream stream0, ArrestConfig value)
		{
		}

		public static bool TryReadArrestConfig(this IBinaryReadStream stream0, out ArrestConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
