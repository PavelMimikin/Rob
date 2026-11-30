using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo
{
	public struct ExternalUserInfo
	{
		public ExternalAccountType AccountType
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String AccountId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DisplayName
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
