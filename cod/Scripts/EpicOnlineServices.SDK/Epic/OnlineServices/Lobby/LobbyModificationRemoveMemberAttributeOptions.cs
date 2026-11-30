using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyModificationRemoveMemberAttributeOptions
	{
		public Utf8String Key
		{
			[IsReadOnly]
			get;
			set; }
	}
}
