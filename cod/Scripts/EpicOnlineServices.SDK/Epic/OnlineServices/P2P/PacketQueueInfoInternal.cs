namespace Epic.OnlineServices.P2P
{
	internal struct PacketQueueInfoInternal : IGettable<PacketQueueInfo>
	{
		private ulong m_IncomingPacketQueueMaxSizeBytes;

		private ulong m_IncomingPacketQueueCurrentSizeBytes;

		private ulong m_IncomingPacketQueueCurrentPacketCount;

		private ulong m_OutgoingPacketQueueMaxSizeBytes;

		private ulong m_OutgoingPacketQueueCurrentSizeBytes;

		private ulong m_OutgoingPacketQueueCurrentPacketCount;

		public void Get(out PacketQueueInfo other)
		{
			other = default(PacketQueueInfo);
		}
	}
}
