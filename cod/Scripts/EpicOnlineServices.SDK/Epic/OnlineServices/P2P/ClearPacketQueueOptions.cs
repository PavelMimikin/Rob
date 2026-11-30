using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P
{
	public struct ClearPacketQueueOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId RemoteUserId
		{
			[IsReadOnly]
			get;
			set; }

		public SocketId? SocketId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
