using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC
{
	public struct SetRoomSettingOptions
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

		public Utf8String SettingName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String SettingValue
		{
			[IsReadOnly]
			get;
			set; }
	}
}
