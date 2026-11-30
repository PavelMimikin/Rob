using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC
{
	public struct AddNotifyParticipantStatusChangedOptions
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
