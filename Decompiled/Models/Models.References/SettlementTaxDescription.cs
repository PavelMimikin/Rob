namespace Models.References;

public static class SettlementTaxDescription
{
	public const int MaxTaxAmount = int.MaxValue;

	public const int MaxCashAmount = int.MaxValue;

	public const float CentralSectorWithoutOwnerTax = 0f;

	public const float CentralSectorWithOwnerTax = 0f;

	public static long TaxCooldown => 0L;

	public static long CashLockDuration => 0L;
}
