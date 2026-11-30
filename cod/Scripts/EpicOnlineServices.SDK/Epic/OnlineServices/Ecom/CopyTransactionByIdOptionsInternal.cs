using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyTransactionByIdOptionsInternal : ISettable<CopyTransactionByIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TransactionId;

		public void Set(ref CopyTransactionByIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
