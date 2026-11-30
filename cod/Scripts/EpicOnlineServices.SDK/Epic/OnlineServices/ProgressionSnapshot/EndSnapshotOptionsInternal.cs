using System;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	internal struct EndSnapshotOptionsInternal : ISettable<EndSnapshotOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_SnapshotId;

		public void Set(ref EndSnapshotOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
