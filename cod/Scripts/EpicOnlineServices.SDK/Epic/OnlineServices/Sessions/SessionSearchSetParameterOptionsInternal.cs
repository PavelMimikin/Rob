using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionSearchSetParameterOptionsInternal : ISettable<SessionSearchSetParameterOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Parameter;

		private ComparisonOp m_ComparisonOp;

		public void Set(ref SessionSearchSetParameterOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
