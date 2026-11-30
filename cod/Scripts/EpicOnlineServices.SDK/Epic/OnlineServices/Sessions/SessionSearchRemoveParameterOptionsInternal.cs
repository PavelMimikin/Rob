using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionSearchRemoveParameterOptionsInternal : ISettable<SessionSearchRemoveParameterOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Key;

		private ComparisonOp m_ComparisonOp;

		public void Set(ref SessionSearchRemoveParameterOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
