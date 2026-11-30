using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	internal struct Reserved02OptionsInternal : ISettable<Reserved02Options>, IDisposable
	{
		private int m_ApiVersion;

		private long m_Reserved1;

		private uint m_Reserved2;

		private uint m_Reserved3;

		private IntPtr m_Reserved4;

		public void Set(ref Reserved02Options other)
		{
		}

		public void Dispose()
		{
		}
	}
}
