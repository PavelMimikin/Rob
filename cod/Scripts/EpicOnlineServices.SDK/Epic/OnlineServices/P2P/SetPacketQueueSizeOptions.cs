using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P
{
	public struct SetPacketQueueSizeOptions
	{
		public ulong IncomingPacketQueueMaxSizeBytes
		{
			[IsReadOnly]
			get;
			set; }

		public ulong OutgoingPacketQueueMaxSizeBytes
		{
			[IsReadOnly]
			get;
			set; }
	}
}
