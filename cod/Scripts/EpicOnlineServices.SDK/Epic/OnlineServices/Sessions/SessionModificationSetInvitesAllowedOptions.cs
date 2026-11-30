using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionModificationSetInvitesAllowedOptions
	{
		public bool InvitesAllowed
		{
			[IsReadOnly]
			get;
			set; }
	}
}
