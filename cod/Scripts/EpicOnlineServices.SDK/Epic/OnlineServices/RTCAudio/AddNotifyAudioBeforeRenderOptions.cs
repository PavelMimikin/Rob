using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct AddNotifyAudioBeforeRenderOptions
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

		public bool UnmixedAudio
		{
			[IsReadOnly]
			get;
			set; }
	}
}
