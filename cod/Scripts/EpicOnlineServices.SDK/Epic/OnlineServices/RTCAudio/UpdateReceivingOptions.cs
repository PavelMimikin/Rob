using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct UpdateReceivingOptions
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

		public bool AudioEnabled
		{
			[IsReadOnly]
			get;
			set; }
	}
}
