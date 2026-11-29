namespace Game.Steam;

public readonly struct SteamTransactionResponse(ulong orderId, bool authorized)
{
	public readonly ulong OrderId = 0uL;

	public readonly bool Authorized = false;
}
