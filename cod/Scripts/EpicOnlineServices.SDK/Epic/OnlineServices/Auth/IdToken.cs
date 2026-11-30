using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct IdToken
	{
		public EpicAccountId AccountId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String JsonWebToken
		{
			[IsReadOnly]
			get;
			set; }
	}
}
