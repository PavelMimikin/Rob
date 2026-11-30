using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct CreateSessionSearchOptions
	{
		public uint MaxSearchResults
		{
			[IsReadOnly]
			get;
			set; }
	}
}
