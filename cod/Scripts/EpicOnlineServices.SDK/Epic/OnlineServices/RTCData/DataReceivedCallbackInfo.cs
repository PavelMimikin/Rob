using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCData
{
	public struct DataReceivedCallbackInfo : ICallbackInfo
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

		public Utf8String RoomName
		{
			[IsReadOnly]
			get;
			set; }

		public ArraySegment<byte> Data
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId ParticipantId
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
