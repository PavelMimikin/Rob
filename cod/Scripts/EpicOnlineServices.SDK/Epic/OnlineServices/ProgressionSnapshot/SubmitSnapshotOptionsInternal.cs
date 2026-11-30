using System;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	internal struct SubmitSnapshotOptionsInternal : ISettable<SubmitSnapshotOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_SnapshotId;

		public void Set(ref SubmitSnapshotOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
