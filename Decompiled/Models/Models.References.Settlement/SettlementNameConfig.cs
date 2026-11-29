using References.Attributes;

namespace Models.References.Settlement;

[BinarySerializable]
public class SettlementNameConfig
{
	public int MinLength { get; }

	public int MaxLength { get; }

	public SettlementNameConfig(int minLength, int maxLength)
	{
	}

	public bool Validate(string name)
	{
		return false;
	}
}
