namespace Game.Global.Payments
{
	public enum PurchaseState
	{
		WaitingPlayer = 0,
		PlayerAuthorized = 1,
		Authorizing = 2,
		WaitingDelivery = 3,
		Delivered = 4,
		DeliveryConfirmed = 5,
		Finished = 6
	}
}
