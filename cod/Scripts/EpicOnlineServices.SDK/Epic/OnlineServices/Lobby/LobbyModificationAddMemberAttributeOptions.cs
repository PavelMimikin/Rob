using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyModificationAddMemberAttributeOptions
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
