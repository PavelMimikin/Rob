using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyDetailsCopyAttributeByKeyOptions
	{
		public Utf8String AttrKey
		{
			[IsReadOnly]
			get;
			set; }
	}
}
