using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct QueryIdTokenOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId TargetAccountId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
