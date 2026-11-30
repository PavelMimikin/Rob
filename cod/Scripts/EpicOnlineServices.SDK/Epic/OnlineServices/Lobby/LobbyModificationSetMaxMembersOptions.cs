using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyModificationSetMaxMembersOptions
	{
		public uint MaxMembers
		{
			[IsReadOnly]
			get;
			set; }
	}
}
