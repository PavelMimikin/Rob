using System;

namespace Epic.OnlineServices.KWS
{
	internal struct QueryPermissionsOptionsInternal : ISettable<QueryPermissionsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref QueryPermissionsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
