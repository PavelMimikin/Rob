using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo
{
	public struct QueryUserInfoByExternalAccountOptions
	{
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
	}
}
