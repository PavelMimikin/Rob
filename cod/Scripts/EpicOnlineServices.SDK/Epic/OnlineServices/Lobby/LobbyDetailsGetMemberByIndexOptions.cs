using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyDetailsGetMemberByIndexOptions
	{
		public uint MemberIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
