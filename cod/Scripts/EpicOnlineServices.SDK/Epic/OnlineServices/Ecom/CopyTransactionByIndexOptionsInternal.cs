using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyTransactionByIndexOptionsInternal : ISettable<CopyTransactionByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_TransactionIndex;

		public void Set(ref CopyTransactionByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
