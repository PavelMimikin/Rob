using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo
{
	public struct CopyExternalUserInfoByAccountIdOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String AccountId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
