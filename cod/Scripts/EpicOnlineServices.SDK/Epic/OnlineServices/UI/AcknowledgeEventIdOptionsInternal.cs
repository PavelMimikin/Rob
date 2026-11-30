using System;

namespace Epic.OnlineServices.UI
{
	internal struct AcknowledgeEventIdOptionsInternal : ISettable<AcknowledgeEventIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private ulong m_UiEventId;

		private Result m_Result;

		public void Set(ref AcknowledgeEventIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
