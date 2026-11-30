using System;

namespace Epic.OnlineServices.P2P
{
	internal struct OnIncomingPacketQueueFullInfoInternal : ICallbackInfoInternal, IGettable<OnIncomingPacketQueueFullInfo>
	{
		private IntPtr m_ClientData;

		private ulong m_PacketQueueMaxSizeBytes;

		private ulong m_PacketQueueCurrentSizeBytes;

		private IntPtr m_OverflowPacketLocalUserId;

		private byte m_OverflowPacketChannel;

		private uint m_OverflowPacketSizeBytes;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnIncomingPacketQueueFullInfo other)
		{
			other = default(OnIncomingPacketQueueFullInfo);
		}
	}
}
