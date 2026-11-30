using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo
{
	public struct CopyExternalUserInfoByAccountTypeOptions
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

		public ExternalAccountType AccountType
		{
			[IsReadOnly]
			get;
			set; }
	}
}
