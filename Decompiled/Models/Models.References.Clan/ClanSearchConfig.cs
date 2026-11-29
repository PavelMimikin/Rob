using References.Attributes;

namespace Models.References.Clan;

[BinarySerializable]
public class ClanSearchConfig
{
	public int MaxResultCount { get; }

	public ExpiringResourceDescription ResourceDescription { get; }

	public int MinLength { get; }

	public int MaxLength { get; }

	public ClanSearchConfig(int maxResultCount, ExpiringResourceDescription resourceDescription, int minLength, int maxLength)
	{
	}

	public bool Validate(string name)
	{
		return false;
	}
}
