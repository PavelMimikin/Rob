using System;

namespace Epic.OnlineServices.Reports
{
	public sealed class ReportsInterface : Handle
	{
		public const int REPORTCONTEXT_MAX_LENGTH = 4096;

		public const int REPORTMESSAGE_MAX_LENGTH = 512;

		public const int SENDPLAYERBEHAVIORREPORT_API_LATEST = 2;

		public ReportsInterface()
		{
		}

		public ReportsInterface(IntPtr innerHandle)
		{
		}

		public void SendPlayerBehaviorReport(ref SendPlayerBehaviorReportOptions options, object clientData, OnSendPlayerBehaviorReportCompleteCallback completionDelegate)
		{
		}
	}
}
