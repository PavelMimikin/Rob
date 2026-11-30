using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct ShowBlockPlayerOptions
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
