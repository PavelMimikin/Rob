using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCData
{
	public struct SendDataOptions
	{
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
	}
}
