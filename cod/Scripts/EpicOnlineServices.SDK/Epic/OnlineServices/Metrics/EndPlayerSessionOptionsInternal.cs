using System;

namespace Epic.OnlineServices.Metrics
{
	internal struct EndPlayerSessionOptionsInternal : ISettable<EndPlayerSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private MetricsAccountIdType m_AccountIdType;

		private EndPlayerSessionOptionsAccountIdInternal m_AccountId;

		public void Set(ref EndPlayerSessionOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
