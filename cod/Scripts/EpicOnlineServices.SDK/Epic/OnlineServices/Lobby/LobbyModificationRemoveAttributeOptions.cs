using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyModificationRemoveAttributeOptions
	{
		public Utf8String Key
		{
			[IsReadOnly]
			get;
			set; }
	}
}
