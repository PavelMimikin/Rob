using System;

namespace Epic.OnlineServices.Mods
{
	internal struct EnumerateModsOptionsInternal : ISettable<EnumerateModsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private ModEnumerationType m_Type;

		public void Set(ref EnumerateModsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
