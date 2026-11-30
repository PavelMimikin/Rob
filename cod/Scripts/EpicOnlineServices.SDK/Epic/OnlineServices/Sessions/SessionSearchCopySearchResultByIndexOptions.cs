using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionSearchCopySearchResultByIndexOptions
	{
		public uint SessionIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
