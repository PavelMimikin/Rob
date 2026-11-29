using Models.Data.Settlement;
using Models.References;

namespace Models.Models.SettlementCash;

public class SettlementCashModel
{
	private readonly SettlementCashPublicData _data;

	public LocationSettlementCashDescription Description { get; }

	public bool IsRequesting
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int TaxCashAmount => 0;

	public int TaxBonusAmount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public long TaxCooldownStartTs
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public long TaxCooldownEndTs => 0L;

	public long CashLockEndTs
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public SettlementCashModel(LocationSettlementCashDescription description, SettlementCashPublicData data)
	{
	}

	public int GetCashLockedAmount(long now)
	{
		return 0;
	}

	public int GetCashAmount(long now)
	{
		return 0;
	}

	public bool CheckPutTax(long now)
	{
		return false;
	}

	public void PutTax(int addAmount)
	{
	}

	public void ClearTax()
	{
	}

	public bool CheckPutLockedCash(long now)
	{
		return false;
	}

	public void PutLockedCash(long now, int addAmount)
	{
	}

	public bool CheckTakeCash(long now)
	{
		return false;
	}

	public void TakeCash(long now, int amount)
	{
	}

	private (int, int) GetCashDataActualState(long now)
	{
		return default;
	}
}
