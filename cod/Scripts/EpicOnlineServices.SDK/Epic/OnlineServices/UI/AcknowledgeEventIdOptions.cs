using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct AcknowledgeEventIdOptions
	{
		public ulong UiEventId
		{
			[IsReadOnly]
			get;
			set; }

		public Result Result
		{
			[IsReadOnly]
			get;
			set; }
	}
}
