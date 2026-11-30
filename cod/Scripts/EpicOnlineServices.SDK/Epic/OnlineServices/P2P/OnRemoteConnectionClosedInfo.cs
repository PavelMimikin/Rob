using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P
{
	public struct OnRemoteConnectionClosedInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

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

		public ConnectionClosedReason Reason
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
