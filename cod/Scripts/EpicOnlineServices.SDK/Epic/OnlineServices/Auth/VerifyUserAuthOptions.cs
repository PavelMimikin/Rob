using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct VerifyUserAuthOptions
	{
		public Token? AuthToken
		{
			[IsReadOnly]
			get;
			set; }
	}
}
