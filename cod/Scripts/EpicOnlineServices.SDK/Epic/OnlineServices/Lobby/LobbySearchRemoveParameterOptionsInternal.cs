using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbySearchRemoveParameterOptionsInternal : ISettable<LobbySearchRemoveParameterOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Key;

		private ComparisonOp m_ComparisonOp;

		public void Set(ref LobbySearchRemoveParameterOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
