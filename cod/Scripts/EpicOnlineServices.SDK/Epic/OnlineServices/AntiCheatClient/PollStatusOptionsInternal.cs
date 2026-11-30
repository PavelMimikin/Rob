using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	internal struct PollStatusOptionsInternal : ISettable<PollStatusOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_OutMessageLength;

		public void Set(ref PollStatusOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
