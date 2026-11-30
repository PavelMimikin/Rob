using System;

namespace Epic.OnlineServices.Stats
{
	internal struct IngestStatOptionsInternal : ISettable<IngestStatOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_Stats;

		private uint m_StatsCount;

		private IntPtr m_TargetUserId;

		public void Set(ref IngestStatOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
