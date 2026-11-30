using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct QueryJoinRoomTokenCompleteCallbackInfo : ICallbackInfo
	{
		public Result ResultCode
		{
			[IsReadOnly]
			get;
			set; }

		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String RoomName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ClientBaseUrl
		{
			[IsReadOnly]
			get;
			set; }

		public uint QueryId
		{
			[IsReadOnly]
			get;
			set; }

		public uint TokenCount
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
