using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct ParseConnectStringOptionsInternal : ISettable<ParseConnectStringOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ConnectString;

		public void Set(ref ParseConnectStringOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
