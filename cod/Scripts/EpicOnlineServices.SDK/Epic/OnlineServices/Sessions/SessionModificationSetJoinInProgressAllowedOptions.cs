using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionModificationSetJoinInProgressAllowedOptions
	{
		public bool AllowJoinInProgress
		{
			[IsReadOnly]
			get;
			set; }
	}
}
