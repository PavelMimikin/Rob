using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionModificationSetJoinInProgressAllowedOptionsInternal : ISettable<SessionModificationSetJoinInProgressAllowedOptions>, IDisposable
	{
		private int m_ApiVersion;

		private int m_AllowJoinInProgress;

		public void Set(ref SessionModificationSetJoinInProgressAllowedOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
