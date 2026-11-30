using System;

namespace Epic.OnlineServices.Stats
{
	internal struct CopyStatByIndexOptionsInternal : ISettable<CopyStatByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private uint m_StatIndex;

		public void Set(ref CopyStatByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
