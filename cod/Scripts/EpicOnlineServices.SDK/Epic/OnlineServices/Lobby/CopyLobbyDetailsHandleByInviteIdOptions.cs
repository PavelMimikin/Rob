using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct CopyLobbyDetailsHandleByInviteIdOptions
	{
		public Utf8String InviteId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
