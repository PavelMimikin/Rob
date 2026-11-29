using References.Attributes;

namespace Models.References.CharacterLaundering;

[BinarySerializable]
public class CharacterLaunderingConfig
{
	public long Period { get; }

	public int DirtyCashPerPeriod { get; }

	public float DirtyToCleanCashModifier { get; }

	public int MaxDirtyCashAmount { get; }

	public CharacterLaunderingConfig(long period, int dirtyCashPerPeriod, float dirtyToCleanCashModifier, int maxDirtyCashAmount)
	{
	}
}
