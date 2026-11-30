using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct CreateLobbyOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint MaxLobbyMembers
		{
			[IsReadOnly]
			get;
			set; }

		public LobbyPermissionLevel PermissionLevel
		{
			[IsReadOnly]
			get;
			set; }

		public bool PresenceEnabled
		{
			[IsReadOnly]
			get;
			set; }

		public bool AllowInvites
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String BucketId
		{
			[IsReadOnly]
			get;
			set; }

		public bool DisableHostMigration
		{
			[IsReadOnly]
			get;
			set; }

		public bool EnableRTCRoom
		{
			[IsReadOnly]
			get;
			set; }

		public LocalRTCOptions? LocalRTCOptions
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String LobbyId
		{
			[IsReadOnly]
			get;
			set; }

		public bool EnableJoinById
		{
			[IsReadOnly]
			get;
			set; }

		public bool RejoinAfterKickRequiresInvite
		{
			[IsReadOnly]
			get;
			set; }

		public uint[] AllowedPlatformIds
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
