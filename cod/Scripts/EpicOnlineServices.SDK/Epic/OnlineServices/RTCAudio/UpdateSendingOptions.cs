using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct UpdateSendingOptions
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

		public RTCAudioStatus AudioStatus
		{
			[IsReadOnly]
			get;
			set; }
	}
}
