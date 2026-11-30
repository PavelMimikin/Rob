using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyModificationSetInvitesAllowedOptions
	{
		public bool InvitesAllowed
		{
			[IsReadOnly]
			get;
			set; }
	}
}
