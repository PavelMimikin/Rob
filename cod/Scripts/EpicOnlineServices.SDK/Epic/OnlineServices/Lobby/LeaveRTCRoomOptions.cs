using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LeaveRTCRoomOptions
	{
		public Utf8String LobbyId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
