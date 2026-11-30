using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct VerifyIdTokenOptions
	{
		public IdToken? IdToken
		{
			[IsReadOnly]
			get;
			set; }
	}
}
