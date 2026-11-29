using System.Collections.Generic;
using Models.References.Steam;
using Models.References.Transaction;

namespace Game.Global.Payments;

public class PaymentsModel
{
	private readonly HashSet<TransactionTierDescription> _availableTiers;

	private bool _hasStoreInfo;

	public StoreInfoState StoreInfoStatus { get; private set; }

	public bool IsLoadingStoreInfo => false;

	public SteamCurrencyDescription Currency { get; private set; }

	public int StoreInfoVersion { get; private set; }

	public List<PurchaseModel> Purchases { get; }

	public void StoreInfoLoading()
	{
	}

	public void StoreInfoFailed()
	{
	}

	public void StoreInfoApply(SteamCurrencyDescription currency, IList<TransactionTierDescription> availableTiers)
	{
	}

	public bool AvailableTier(TransactionTierDescription transactionTierDescription)
	{
		return false;
	}

	public PurchaseModel FindPurchase(string orderId)
	{
		return null;
	}

	public PurchaseModel FindPurchaseByTransactionId(string transactionId)
	{
		return null;
	}
}
