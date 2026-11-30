using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyDetailsCopyMemberAttributeByKeyOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String AttrKey
		{
			[IsReadOnly]
			get;
			set; }
	}
}
