using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC
{
	public struct JoinRoomOptions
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

		public Utf8String ClientBaseUrl
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ParticipantToken
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId ParticipantId
		{
			[IsReadOnly]
			get;
			set; }

		public JoinRoomFlags Flags
		{
			[IsReadOnly]
			get;
			set; }

		public bool ManualAudioInputEnabled
		{
			[IsReadOnly]
			get;
			set; }

		public bool ManualAudioOutputEnabled
		{
			[IsReadOnly]
			get;
			set; }
	}
}
