using System;

namespace Epic.OnlineServices.Mods
{
	internal struct UninstallModOptionsInternal : ISettable<UninstallModOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_Mod;

		public void Set(ref UninstallModOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
