using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo
{
	public struct CopyExternalUserInfoByIndexOptions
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

		public uint Index
		{
			[IsReadOnly]
			get;
			set; }
	}
}
