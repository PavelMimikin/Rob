using System;

namespace Epic.OnlineServices.Presence
{
	internal struct PresenceChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<PresenceChangedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_PresenceUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out PresenceChangedCallbackInfo other)
		{
			other = default(PresenceChangedCallbackInfo);
		}
	}
}
