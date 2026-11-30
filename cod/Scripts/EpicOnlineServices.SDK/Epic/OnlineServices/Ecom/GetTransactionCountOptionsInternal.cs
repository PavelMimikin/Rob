using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct GetTransactionCountOptionsInternal : ISettable<GetTransactionCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref GetTransactionCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
