using System;

namespace Epic.OnlineServices.Metrics
{
	internal struct BeginPlayerSessionOptionsInternal : ISettable<BeginPlayerSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private MetricsAccountIdType m_AccountIdType;

		private BeginPlayerSessionOptionsAccountIdInternal m_AccountId;

		private IntPtr m_DisplayName;

		private UserControllerType m_ControllerType;

		private IntPtr m_ServerIp;

		private IntPtr m_GameSessionId;

		public void Set(ref BeginPlayerSessionOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
