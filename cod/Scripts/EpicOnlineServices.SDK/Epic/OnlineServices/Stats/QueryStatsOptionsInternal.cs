using System;

namespace Epic.OnlineServices.Stats
{
	internal struct QueryStatsOptionsInternal : ISettable<QueryStatsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private long m_StartTime;

		private long m_EndTime;

		private IntPtr m_StatNames;

		private uint m_StatNamesCount;

		private IntPtr m_TargetUserId;

		public void Set(ref QueryStatsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
