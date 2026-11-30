using System;

namespace Epic.OnlineServices.Auth
{
	internal struct LinkAccountOptionsInternal : ISettable<LinkAccountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private LinkAccountFlags m_LinkAccountFlags;

		private IntPtr m_ContinuanceToken;

		private IntPtr m_LocalUserId;

		public void Set(ref LinkAccountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
