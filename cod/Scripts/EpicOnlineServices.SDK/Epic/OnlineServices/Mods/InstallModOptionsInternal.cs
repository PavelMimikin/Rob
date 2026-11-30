using System;

namespace Epic.OnlineServices.Mods
{
	internal struct InstallModOptionsInternal : ISettable<InstallModOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_Mod;

		private int m_RemoveAfterExit;

		public void Set(ref InstallModOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
