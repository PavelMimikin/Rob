using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct IdToken
	{
		public ProductUserId ProductUserId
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
