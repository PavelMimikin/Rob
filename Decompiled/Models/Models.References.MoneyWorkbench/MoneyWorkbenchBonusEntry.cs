using References.Attributes;

namespace Models.References.MoneyWorkbench;

[BinarySerializable]
public class MoneyWorkbenchBonusEntry
{
	public int Amount { get; }

	public int Bonus { get; }

	public MoneyWorkbenchBonusEntry(int amount, int bonus)
	{
	}
}
