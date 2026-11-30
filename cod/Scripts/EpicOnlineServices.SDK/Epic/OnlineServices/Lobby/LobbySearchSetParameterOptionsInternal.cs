using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbySearchSetParameterOptionsInternal : ISettable<LobbySearchSetParameterOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Parameter;

		private ComparisonOp m_ComparisonOp;

		public void Set(ref LobbySearchSetParameterOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
