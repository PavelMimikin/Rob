using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct IsRTCRoomConnectedOptions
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
