using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyDetailsCopyAttributeByIndexOptions
	{
		public uint AttrIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
