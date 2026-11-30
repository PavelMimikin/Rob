using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo
{
	public struct GetExternalUserInfoCountOptions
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
	}
}
