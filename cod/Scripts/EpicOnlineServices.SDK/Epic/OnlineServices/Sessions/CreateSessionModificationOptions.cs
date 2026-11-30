using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct CreateSessionModificationOptions
	{
		public Utf8String SessionName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String BucketId
		{
			[IsReadOnly]
			get;
			set; }

		public uint MaxPlayers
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

		public Utf8String SessionId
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
