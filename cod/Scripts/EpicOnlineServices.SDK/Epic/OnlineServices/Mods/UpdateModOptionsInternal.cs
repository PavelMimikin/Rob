using System;

namespace Epic.OnlineServices.Mods
{
	internal struct UpdateModOptionsInternal : ISettable<UpdateModOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_Mod;

		public void Set(ref UpdateModOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
