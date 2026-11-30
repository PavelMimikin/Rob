using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public struct SetUserLoginStatusOptions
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

		public LoginStatus CurrentLoginStatus
		{
			[IsReadOnly]
			get;
			set; }
	}
}
