using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct RegisterEventOptionsInternal : ISettable<RegisterEventOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_EventId;

		private IntPtr m_EventName;

		private AntiCheatCommonEventType m_EventType;

		private uint m_ParamDefsCount;

		private IntPtr m_ParamDefs;

		public void Set(ref RegisterEventOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
