using System;

namespace Epic.OnlineServices.KWS
{
	internal struct GetPermissionByKeyOptionsInternal : ISettable<GetPermissionByKeyOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_Key;

		public void Set(ref GetPermissionByKeyOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
