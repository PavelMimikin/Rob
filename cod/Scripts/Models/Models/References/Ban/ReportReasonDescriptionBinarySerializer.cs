using Framework.Core.BinaryStream;

namespace Models.References.Ban
{
	public static class ReportReasonDescriptionBinarySerializer
	{
		public static void WriteReportReasonDescription(this IBinaryWriteStream stream0, ReportReasonDescription value)
		{
		}

		public static bool TryReadReportReasonDescription(this IBinaryReadStream stream0, out ReportReasonDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
