using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct PinGrantInfo
	{
		public Utf8String UserCode
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String VerificationURI
		{
			[IsReadOnly]
			get;
			set; }

		public int ExpiresIn
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String VerificationURIComplete
		{
			[IsReadOnly]
			get;
			set; }
	}
}
