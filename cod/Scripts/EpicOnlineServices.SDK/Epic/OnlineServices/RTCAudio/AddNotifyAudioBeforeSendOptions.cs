using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct AddNotifyAudioBeforeSendOptions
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
