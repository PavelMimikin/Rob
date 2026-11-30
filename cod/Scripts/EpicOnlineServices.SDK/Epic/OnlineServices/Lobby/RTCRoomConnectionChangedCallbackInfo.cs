using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct RTCRoomConnectionChangedCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String LobbyId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsConnected
		{
			[IsReadOnly]
			get;
			set; }

		public Result DisconnectReason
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
