using Framework.Core.BinaryStream;

namespace Models.References.Ban
{
	public static class ReportConfigBinarySerializer
	{
		public static void WriteReportConfig(this IBinaryWriteStream stream0, ReportConfig value)
		{
		}

		public static bool TryReadReportConfig(this IBinaryReadStream stream0, out ReportConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
