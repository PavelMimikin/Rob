using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC
{
	public struct BlockParticipantOptions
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

		public ProductUserId ParticipantId
		{
			[IsReadOnly]
			get;
			set; }

		public bool Blocked
		{
			[IsReadOnly]
			get;
			set; }
	}
}
