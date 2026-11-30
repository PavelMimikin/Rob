using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct LogPlayerUseWeaponOptionsInternal : ISettable<LogPlayerUseWeaponOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UseWeaponData;

		public void Set(ref LogPlayerUseWeaponOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
