using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyDetailsInfo
	{
		public Utf8String LobbyId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LobbyOwnerUserId
		{
			[IsReadOnly]
			get;
			set; }

		public LobbyPermissionLevel PermissionLevel
		{
			[IsReadOnly]
			get;
			set; }

		public uint AvailableSlots
		{
			[IsReadOnly]
			get;
			set; }

		public uint MaxMembers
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

		public bool AllowHostMigration
		{
			[IsReadOnly]
			get;
			set; }

		public bool RTCRoomEnabled
		{
			[IsReadOnly]
			get;
			set; }

		public bool AllowJoinById
		{
			[IsReadOnly]
			get;
			set; }

		public bool RejoinAfterKickRequiresInvite
		{
			[IsReadOnly]
			get;
			set; }

		public bool PresenceEnabled
		{
			[IsReadOnly]
			get;
			set; }

		public uint[] AllowedPlatformIds
		{
			[IsReadOnly]
			get;
			set; }
	}
}
