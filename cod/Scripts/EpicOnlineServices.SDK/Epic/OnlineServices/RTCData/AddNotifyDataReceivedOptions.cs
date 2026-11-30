using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCData
{
	public struct AddNotifyDataReceivedOptions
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
	}
}
