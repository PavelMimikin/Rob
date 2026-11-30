using System;

namespace Epic.OnlineServices.P2P
{
	internal struct OnPeerConnectionEstablishedInfoInternal : ICallbackInfoInternal, IGettable<OnPeerConnectionEstablishedInfo>
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RemoteUserId;

		private IntPtr m_SocketId;

		private ConnectionEstablishedType m_ConnectionType;

		private NetworkConnectionType m_NetworkType;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnPeerConnectionEstablishedInfo other)
		{
			other = default(OnPeerConnectionEstablishedInfo);
		}
	}
}
