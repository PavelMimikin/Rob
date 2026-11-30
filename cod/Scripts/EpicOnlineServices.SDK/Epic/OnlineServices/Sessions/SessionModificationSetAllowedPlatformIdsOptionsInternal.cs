using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionModificationSetAllowedPlatformIdsOptionsInternal : ISettable<SessionModificationSetAllowedPlatformIdsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AllowedPlatformIds;

		private uint m_AllowedPlatformIdsCount;

		public void Set(ref SessionModificationSetAllowedPlatformIdsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
