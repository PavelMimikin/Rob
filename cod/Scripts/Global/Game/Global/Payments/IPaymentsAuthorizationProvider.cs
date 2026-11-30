namespace Game.Global.Payments
{
	public interface IPaymentsAuthorizationProvider
	{
		bool TryDequeueAuthorization(out string orderId, out bool authorized);
	}
}
