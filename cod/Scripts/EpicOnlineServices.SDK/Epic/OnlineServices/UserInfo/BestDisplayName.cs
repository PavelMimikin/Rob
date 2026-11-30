using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo
{
	public struct BestDisplayName
	{
		public EpicAccountId UserId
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

		public Utf8String Nickname
		{
			[IsReadOnly]
			get;
			set; }

		public uint PlatformType
		{
			[IsReadOnly]
			get;
			set; }
	}
}
