using Game.Global.Payments;

namespace Game.Steam
{
	public class SteamPaymentsAuthorizationProvider : IPaymentsAuthorizationProvider
	{
		private readonly ISteamAdapter _steamAdapter;

		public SteamPaymentsAuthorizationProvider(ISteamAdapter steamAdapter)
		{
		}

		public bool TryDequeueAuthorization(out string orderId, out bool authorized)
		{
			orderId = null;
			authorized = default(bool);
			return false;
		}
	}
}
