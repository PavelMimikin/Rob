using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbySearchSetMaxResultsOptions
	{
		public uint MaxResults
		{
			[IsReadOnly]
			get;
			set; }
	}
}
