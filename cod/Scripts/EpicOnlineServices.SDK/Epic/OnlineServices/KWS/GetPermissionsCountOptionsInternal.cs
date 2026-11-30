using System;

namespace Epic.OnlineServices.KWS
{
	internal struct GetPermissionsCountOptionsInternal : ISettable<GetPermissionsCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref GetPermissionsCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
