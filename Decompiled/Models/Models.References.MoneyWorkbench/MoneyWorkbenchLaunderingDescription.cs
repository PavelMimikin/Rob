using Models.References.Inventory;

namespace Models.References.MoneyWorkbench;

public static class MoneyWorkbenchLaunderingDescription
{
	public const int MaxCashAmount = int.MaxValue;

	public const int TakeCashStep = 25000;

	private static readonly InventoryItemDescription _cashItem;

	public static int DirtyCashPerPeriodBase => 0;

	public static long Period => 0L;

	public static float DirtyToCleanCashModifier => 0f;

	public static bool TryGetRecyclableItemDirtyCashValue(InventoryItemDescription item, out int value)
	{
		value = default;
		return false;
	}

	public static int GetCashPileIndexByAmount(int amount, int[] moneyWorkbenchCashPileSizeIntervals)
	{
		return 0;
	}
}
