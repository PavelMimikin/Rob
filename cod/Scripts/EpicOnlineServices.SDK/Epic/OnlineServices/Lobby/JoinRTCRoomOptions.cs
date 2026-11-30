using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct JoinRTCRoomOptions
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

		public LocalRTCOptions? LocalRTCOptions
		{
			[IsReadOnly]
			get;
			set; }
	}
}
