using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct AddNotifyParticipantUpdatedOptions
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
