using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P
{
	public struct OnIncomingPacketQueueFullInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public ulong PacketQueueMaxSizeBytes
		{
			[IsReadOnly]
			get;
			set; }

		public ulong PacketQueueCurrentSizeBytes
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId OverflowPacketLocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public byte OverflowPacketChannel
		{
			[IsReadOnly]
			get;
			set; }

		public uint OverflowPacketSizeBytes
		{
			[IsReadOnly]
			get;
			set; }

		public object GetClientData()
		{
			return null;
		}

		public Result? GetResultCode()
		{
			return null;
		}
	}
}
