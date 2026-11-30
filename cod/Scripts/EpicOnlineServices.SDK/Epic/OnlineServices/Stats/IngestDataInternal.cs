using System;

namespace Epic.OnlineServices.Stats
{
	internal struct IngestDataInternal : ISettable<IngestData>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_StatName;

		private int m_IngestAmount;

		public void Set(ref IngestData other)
		{
		}

		public void Dispose()
		{
		}
	}
}
