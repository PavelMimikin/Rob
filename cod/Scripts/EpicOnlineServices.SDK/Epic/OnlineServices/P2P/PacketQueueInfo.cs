using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P
{
	public struct PacketQueueInfo
	{
		public ulong IncomingPacketQueueMaxSizeBytes
		{
			[IsReadOnly]
			get;
			set; }

		public ulong IncomingPacketQueueCurrentSizeBytes
		{
			[IsReadOnly]
			get;
			set; }

		public ulong IncomingPacketQueueCurrentPacketCount
		{
			[IsReadOnly]
			get;
			set; }

		public ulong OutgoingPacketQueueMaxSizeBytes
		{
			[IsReadOnly]
			get;
			set; }

		public ulong OutgoingPacketQueueCurrentSizeBytes
		{
			[IsReadOnly]
			get;
			set; }

		public ulong OutgoingPacketQueueCurrentPacketCount
		{
			[IsReadOnly]
			get;
			set; }
	}
}
