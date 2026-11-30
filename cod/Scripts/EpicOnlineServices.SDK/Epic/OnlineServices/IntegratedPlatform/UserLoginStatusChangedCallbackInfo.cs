using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public struct UserLoginStatusChangedCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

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

		public EpicAccountId AccountId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId ProductUserId
		{
			[IsReadOnly]
			get;
			set; }

		public LoginStatus PreviousLoginStatus
		{
			[IsReadOnly]
			get;
			set; }

		public LoginStatus CurrentLoginStatus
		{
			[IsReadOnly]
			get;
			set; }

		public object GetClientData()
		{
			return null;
		}

		public Result? GetResultCode()
		{
			return null;
		}
	}
}
