using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct LoginOptions
	{
		public Credentials? Credentials
		{
			[IsReadOnly]
			get;
			set; }

		public AuthScopeFlags ScopeFlags
		{
			[IsReadOnly]
			get;
			set; }

		public LoginFlags LoginFlags
		{
			[IsReadOnly]
			get;
			set; }
	}
}
