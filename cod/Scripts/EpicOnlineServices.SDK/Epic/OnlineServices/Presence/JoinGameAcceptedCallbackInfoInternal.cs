using System;

namespace Epic.OnlineServices.Presence
{
	internal struct JoinGameAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinGameAcceptedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_JoinInfo;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		private ulong m_UiEventId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out JoinGameAcceptedCallbackInfo other)
		{
			other = default(JoinGameAcceptedCallbackInfo);
		}
	}
}
