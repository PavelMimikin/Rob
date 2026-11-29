using References.Attributes;

namespace Models.References.Clan;

[BinarySerializable]
public class ClanNameConfig
{
	public int MinLength { get; }

	public int MaxLength { get; }

	public ClanNameConfig(int minLength, int maxLength)
	{
	}

	public bool Validate(string name)
	{
		return false;
	}
}
