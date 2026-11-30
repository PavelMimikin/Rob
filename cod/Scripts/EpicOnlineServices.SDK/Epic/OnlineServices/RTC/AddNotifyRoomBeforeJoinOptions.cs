using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC
{
	public struct AddNotifyRoomBeforeJoinOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
