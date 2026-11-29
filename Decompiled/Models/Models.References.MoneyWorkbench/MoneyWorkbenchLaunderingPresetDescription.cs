namespace Models.References.MoneyWorkbench;

public class MoneyWorkbenchLaunderingPresetDescription
{
	public long Period { get; }

	public int DirtyCashPerPeriodBase { get; }

	public float DirtyToCleanCashModifier { get; }

	public static MoneyWorkbenchLaunderingPresetDescription Develop { get; }

	private MoneyWorkbenchLaunderingPresetDescription(long period, int dirtyCashPerPeriodBase, float dirtyToCleanCashModifier)
	{
	}
}
