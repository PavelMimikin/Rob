using System;

namespace Epic.OnlineServices.KWS
{
	internal struct CopyPermissionByIndexOptionsInternal : ISettable<CopyPermissionByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_Index;

		public void Set(ref CopyPermissionByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
