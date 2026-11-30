using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct HardMuteMemberOptions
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

		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public bool HardMute
		{
			[IsReadOnly]
			get;
			set; }
	}
}
