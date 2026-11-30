using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbySearchCopySearchResultByIndexOptions
	{
		public uint LobbyIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
