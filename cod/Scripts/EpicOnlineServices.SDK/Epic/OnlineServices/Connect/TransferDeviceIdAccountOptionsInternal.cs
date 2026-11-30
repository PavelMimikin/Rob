using System;

namespace Epic.OnlineServices.Connect
{
	internal struct TransferDeviceIdAccountOptionsInternal : ISettable<TransferDeviceIdAccountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PrimaryLocalUserId;

		private IntPtr m_LocalDeviceUserId;

		private IntPtr m_ProductUserIdToPreserve;

		public void Set(ref TransferDeviceIdAccountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
