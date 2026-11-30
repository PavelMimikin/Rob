using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct QueryFileOptionsInternal : ISettable<QueryFileOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_Filename;

		public void Set(ref QueryFileOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
