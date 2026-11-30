using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct JoinSessionAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinSessionAcceptedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private ulong m_UiEventId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out JoinSessionAcceptedCallbackInfo other)
		{
			other = default(JoinSessionAcceptedCallbackInfo);
		}
	}
}
