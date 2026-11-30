using System;

namespace Epic.OnlineServices.Connect
{
	internal struct LinkAccountOptionsInternal : ISettable<LinkAccountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_ContinuanceToken;

		public void Set(ref LinkAccountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
