using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo
{
	public struct QueryUserInfoByDisplayNameOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DisplayName
		{
			[IsReadOnly]
			get;
			set; }
	}
}
