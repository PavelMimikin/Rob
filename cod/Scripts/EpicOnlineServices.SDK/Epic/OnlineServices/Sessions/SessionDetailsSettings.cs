using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionDetailsSettings
	{
		public Utf8String BucketId
		{
			[IsReadOnly]
			get;
			set; }

		public uint NumPublicConnections
		{
			[IsReadOnly]
			get;
			set; }

		public bool AllowJoinInProgress
		{
			[IsReadOnly]
			get;
			set; }

		public OnlineSessionPermissionLevel PermissionLevel
		{
			[IsReadOnly]
			get;
			set; }

		public bool InvitesAllowed
		{
			[IsReadOnly]
			get;
			set; }

		public bool SanctionsEnabled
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
