using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo
{
	public struct UserInfoData
	{
		public EpicAccountId UserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Country
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DisplayName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String PreferredLanguage
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Nickname
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DisplayNameSanitized
		{
			[IsReadOnly]
			get;
			set; }
	}
}
