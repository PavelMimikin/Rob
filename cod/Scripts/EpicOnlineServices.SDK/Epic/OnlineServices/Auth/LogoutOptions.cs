using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct LogoutOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
