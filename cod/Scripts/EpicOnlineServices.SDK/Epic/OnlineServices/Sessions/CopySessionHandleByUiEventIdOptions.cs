using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct CopySessionHandleByUiEventIdOptions
	{
		public ulong UiEventId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
