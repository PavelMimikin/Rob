using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct SetClientDetailsOptionsInternal : ISettable<SetClientDetailsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ClientHandle;

		private AntiCheatCommonClientFlags m_ClientFlags;

		private AntiCheatCommonClientInput m_ClientInputMethod;

		public void Set(ref SetClientDetailsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
