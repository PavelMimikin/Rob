using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform
{
	public struct ClientCredentials
	{
		public Utf8String ClientId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ClientSecret
		{
			[IsReadOnly]
			get;
			set; }
	}
}
