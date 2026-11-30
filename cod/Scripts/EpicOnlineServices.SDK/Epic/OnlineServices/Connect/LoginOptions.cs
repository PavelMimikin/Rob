using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct LoginOptions
	{
		public Credentials? Credentials
		{
			[IsReadOnly]
			get;
			set; }

		public UserLoginInfo? UserLoginInfo
		{
			[IsReadOnly]
			get;
			set; }
	}
}
