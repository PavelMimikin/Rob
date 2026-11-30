using System;

namespace Epic.OnlineServices.KWS
{
	internal struct RequestPermissionsOptionsInternal : ISettable<RequestPermissionsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_PermissionKeyCount;

		private IntPtr m_PermissionKeys;

		public void Set(ref RequestPermissionsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
