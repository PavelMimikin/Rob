using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public struct FinalizeDeferredUserLogoutOptions
	{
		public Utf8String PlatformType
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String LocalPlatformUserId
		{
			[IsReadOnly]
			get;
			set; }

		public LoginStatus ExpectedLoginStatus
		{
			[IsReadOnly]
			get;
			set; }
	}
}
