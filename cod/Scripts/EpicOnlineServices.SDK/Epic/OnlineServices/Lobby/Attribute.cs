using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct Attribute
	{
		public AttributeData? Data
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
