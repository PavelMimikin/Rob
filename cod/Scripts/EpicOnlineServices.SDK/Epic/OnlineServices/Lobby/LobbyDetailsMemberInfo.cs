using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyDetailsMemberInfo
	{
		public ProductUserId UserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint Platform
		{
			[IsReadOnly]
			get;
			set; }

		public bool AllowsCrossplay
		{
			[IsReadOnly]
			get;
			set; }
	}
}
