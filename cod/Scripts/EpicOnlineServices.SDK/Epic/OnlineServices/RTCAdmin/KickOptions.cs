using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct KickOptions
	{
		public Utf8String RoomName
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
