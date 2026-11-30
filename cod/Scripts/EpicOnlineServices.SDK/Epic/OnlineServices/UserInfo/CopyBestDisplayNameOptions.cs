using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo
{
	public struct CopyBestDisplayNameOptions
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
