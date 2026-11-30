using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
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
