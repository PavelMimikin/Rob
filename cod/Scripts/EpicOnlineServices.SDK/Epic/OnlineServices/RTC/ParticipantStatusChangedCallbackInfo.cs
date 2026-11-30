using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC
{
	public struct ParticipantStatusChangedCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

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

		public ProductUserId ParticipantId
		{
			[IsReadOnly]
			get;
			set; }

		public RTCParticipantStatus ParticipantStatus
		{
			[IsReadOnly]
			get;
			set; }

		public ParticipantMetadata[] ParticipantMetadata
		{
			[IsReadOnly]
			get;
			set; }

		public bool ParticipantInBlocklist
		{
			[IsReadOnly]
			get;
			set; }

		public object GetClientData()
		{
			return null;
		}

		public Result? GetResultCode()
		{
			return null;
		}
	}
}
