using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct RegisterPlayersOptions
	{
		public Utf8String SessionName
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId[] PlayersToRegister
		{
			[IsReadOnly]
			get;
			set; }
	}
}
