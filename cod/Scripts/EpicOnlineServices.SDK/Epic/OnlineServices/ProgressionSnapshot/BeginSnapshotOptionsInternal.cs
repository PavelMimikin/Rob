using System;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	internal struct BeginSnapshotOptionsInternal : ISettable<BeginSnapshotOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref BeginSnapshotOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
