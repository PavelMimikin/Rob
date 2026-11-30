using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct SetParticipantHardMuteOptions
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

		public bool Mute
		{
			[IsReadOnly]
			get;
			set; }
	}
}
