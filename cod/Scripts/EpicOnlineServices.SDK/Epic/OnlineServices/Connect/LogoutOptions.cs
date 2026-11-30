using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct LogoutOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
