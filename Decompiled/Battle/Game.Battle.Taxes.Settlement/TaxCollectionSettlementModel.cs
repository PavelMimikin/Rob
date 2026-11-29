namespace Game.Battle.Taxes.Settlement;

public class TaxCollectionSettlementModel
{
	public bool HasSettlementOwner;

	public bool IsPlayerOwner;

	public bool HasActiveTaxes;

	public long TimeToActiveTaxes;

	public long TaxCooldownEndTs;

	public string OwnerNickname;

	public bool CanPlayerStartCollection => false;

	public bool CanTakeTax => false;
}
