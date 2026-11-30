using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct CreateLobbySearchOptions
	{
		public uint MaxResults
		{
			[IsReadOnly]
			get;
			set; }
	}
}
