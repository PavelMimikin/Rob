using System.Runtime.CompilerServices;

namespace Game.Steam
{
	[IsReadOnly]
	public struct SteamTransactionResponse
	{
		public readonly ulong OrderId;

		public readonly bool Authorized;

		public SteamTransactionResponse(ulong orderId, bool authorized)
		{
			OrderId = 0uL;
			Authorized = false;
		}
	}
}
