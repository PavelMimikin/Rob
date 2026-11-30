using System;

namespace Epic.OnlineServices.P2P
{
	internal struct OnRemoteConnectionClosedInfoInternal : ICallbackInfoInternal, IGettable<OnRemoteConnectionClosedInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RemoteUserId;

		private IntPtr m_SocketId;

		private ConnectionClosedReason m_Reason;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnRemoteConnectionClosedInfo other)
		{
			other = default(OnRemoteConnectionClosedInfo);
		}
	}
}
