using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo
{
	public struct QueryUserInfoByExternalAccountCallbackInfo : ICallbackInfo
	{
		public Result ResultCode
		{
			[IsReadOnly]
			get;
			set; }

		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ExternalAccountId
		{
			[IsReadOnly]
			get;
			set; }

		public ExternalAccountType AccountType
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId TargetUserId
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
