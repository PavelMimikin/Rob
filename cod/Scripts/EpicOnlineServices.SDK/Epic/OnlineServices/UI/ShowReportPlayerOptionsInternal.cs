using System;

namespace Epic.OnlineServices.UI
{
	internal struct ShowReportPlayerOptionsInternal : ISettable<ShowReportPlayerOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref ShowReportPlayerOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
