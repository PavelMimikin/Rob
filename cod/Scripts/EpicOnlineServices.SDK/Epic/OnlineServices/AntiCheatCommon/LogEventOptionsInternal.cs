using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct LogEventOptionsInternal : ISettable<LogEventOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ClientHandle;

		private uint m_EventId;

		private uint m_ParamsCount;

		private IntPtr m_Params;

		public void Set(ref LogEventOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
