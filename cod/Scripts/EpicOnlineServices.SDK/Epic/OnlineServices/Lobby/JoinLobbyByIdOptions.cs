using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct JoinLobbyByIdOptions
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

		public bool PresenceEnabled
		{
			[IsReadOnly]
			get;
			set; }

		public LocalRTCOptions? LocalRTCOptions
		{
			[IsReadOnly]
			get;
			set; }

		public bool CrossplayOptOut
		{
			[IsReadOnly]
			get;
			set; }

		public LobbyRTCRoomJoinActionType RTCRoomJoinActionType
		{
			[IsReadOnly]
			get;
			set; }
	}
}
