namespace Game.Battle.Taxes.Clan;

public class TaxCollectionClanModel
{
	public bool HasClan;

	public bool IsPlayerLeader;

	public bool IsInClanSettlement;

	public bool HasConquests;

	public bool HasActiveTaxes;

	public long TaxCooldownEndTs;

	public long TimeToActiveTaxes;

	public bool CanPlayerSeeTimer => false;

	public bool CanPlayerStartCollection => false;

	public bool CanTakeTax => false;
}
