using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct CopyPresenceOptions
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
