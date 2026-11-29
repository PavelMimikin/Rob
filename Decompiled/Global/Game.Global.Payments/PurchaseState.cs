namespace Game.Global.Payments;

public enum PurchaseState
{
	WaitingPlayer,
	PlayerAuthorized,
	Authorizing,
	WaitingDelivery,
	Delivered,
	DeliveryConfirmed,
	Finished
}
