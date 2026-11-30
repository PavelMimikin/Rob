using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionModificationSetMaxPlayersOptions
	{
		public uint MaxPlayers
		{
			[IsReadOnly]
			get;
			set; }
	}
}
