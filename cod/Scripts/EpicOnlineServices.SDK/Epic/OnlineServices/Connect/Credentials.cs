using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct Credentials
	{
		public Utf8String Token
		{
			[IsReadOnly]
			get;
			set; }

		public ExternalCredentialType Type
		{
			[IsReadOnly]
			get;
			set; }
	}
}
