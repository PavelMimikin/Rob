using System;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	internal struct DeleteSnapshotOptionsInternal : ISettable<DeleteSnapshotOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref DeleteSnapshotOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
