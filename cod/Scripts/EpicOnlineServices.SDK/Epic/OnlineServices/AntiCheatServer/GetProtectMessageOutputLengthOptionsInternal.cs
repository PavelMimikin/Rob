using System;

namespace Epic.OnlineServices.AntiCheatServer
{
	internal struct GetProtectMessageOutputLengthOptionsInternal : ISettable<GetProtectMessageOutputLengthOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_DataLengthBytes;

		public void Set(ref GetProtectMessageOutputLengthOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
