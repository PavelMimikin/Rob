using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyModificationAddAttributeOptions
	{
		public AttributeData? Attribute
		{
			[IsReadOnly]
			get;
			set; }

		public LobbyAttributeVisibility Visibility
		{
			[IsReadOnly]
			get;
			set; }
	}
}
