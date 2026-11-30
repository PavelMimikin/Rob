using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct AccountFeatureRestrictedInfo
	{
		public Utf8String VerificationURI
		{
			[IsReadOnly]
			get;
			set; }
	}
}
