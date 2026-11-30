using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo
{
	public struct CopyBestDisplayNameWithPlatformOptions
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

		public uint TargetPlatformType
		{
			[IsReadOnly]
			get;
			set; }
	}
}
