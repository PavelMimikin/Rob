using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct SendAudioOptions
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

		public AudioBuffer? Buffer
		{
			[IsReadOnly]
			get;
			set; }
	}
}
