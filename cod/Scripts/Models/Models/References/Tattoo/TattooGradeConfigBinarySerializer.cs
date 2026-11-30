using Framework.Core.BinaryStream;

namespace Models.References.Tattoo
{
	public static class TattooGradeConfigBinarySerializer
	{
		public static void WriteTattooGradeConfig(this IBinaryWriteStream stream0, TattooGradeConfig value)
		{
		}

		public static bool TryReadTattooGradeConfig(this IBinaryReadStream stream0, out TattooGradeConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
