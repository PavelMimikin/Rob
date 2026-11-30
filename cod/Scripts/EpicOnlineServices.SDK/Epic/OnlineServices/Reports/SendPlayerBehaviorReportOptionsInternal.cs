using System;

namespace Epic.OnlineServices.Reports
{
	internal struct SendPlayerBehaviorReportOptionsInternal : ISettable<SendPlayerBehaviorReportOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ReporterUserId;

		private IntPtr m_ReportedUserId;

		private PlayerReportsCategory m_Category;

		private IntPtr m_Message;

		private IntPtr m_Context;

		public void Set(ref SendPlayerBehaviorReportOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
