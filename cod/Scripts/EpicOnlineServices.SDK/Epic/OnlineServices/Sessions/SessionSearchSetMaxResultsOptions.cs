using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionSearchSetMaxResultsOptions
	{
		public uint MaxSearchResults
		{
			[IsReadOnly]
			get;
			set; }
	}
}
