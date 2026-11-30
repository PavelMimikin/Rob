using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct UnregisterPlayersOptions
	{
		public Utf8String SessionName
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId[] PlayersToUnregister
		{
			[IsReadOnly]
			get;
			set; }
	}
}
