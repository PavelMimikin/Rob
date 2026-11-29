using References.Attributes;

namespace Models.References.Bribe;

[BinarySerializable]
public class BribeConfig
{
	public int StepCoinsAmount { get; }

	public int MaxCoinsAmount { get; }

	public bool CanSpendRemainder { get; }

	public BribeConfig(int stepCoinsAmount, int maxCoinsAmount, bool canSpendRemainder)
	{
	}
}
