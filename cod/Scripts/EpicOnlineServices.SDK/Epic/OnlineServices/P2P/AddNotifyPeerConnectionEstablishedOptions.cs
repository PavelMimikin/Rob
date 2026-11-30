using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P
{
	public struct AddNotifyPeerConnectionEstablishedOptions
	{
		public ProductUserId LocalUserId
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
