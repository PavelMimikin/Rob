using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct QueryJoinRoomTokenOptions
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

		public ProductUserId[] TargetUserIds
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String TargetUserIpAddresses
		{
			[IsReadOnly]
			get;
			set; }
	}
}
