using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC
{
	public struct LeaveRoomOptions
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
