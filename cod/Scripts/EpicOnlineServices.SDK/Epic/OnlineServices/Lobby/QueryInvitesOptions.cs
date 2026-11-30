using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct QueryInvitesOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
