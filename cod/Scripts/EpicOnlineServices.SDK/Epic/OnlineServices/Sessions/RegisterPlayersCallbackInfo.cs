using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct RegisterPlayersCallbackInfo : ICallbackInfo
	{
		public Result ResultCode
		{
			[IsReadOnly]
			get;
			set; }

		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId[] RegisteredPlayers
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId[] SanctionedPlayers
		{
			[IsReadOnly]
			get;
			set; }

		public object GetClientData()
		{
			return null;
		}

		public Result? GetResultCode()
		{
			return null;
		}
	}
}
