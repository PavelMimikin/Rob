using References.Attributes;

namespace Models.References.Clan;

[BinarySerializable]
public class ClanTagConfig
{
	public int Length { get; }

	public ClanTagConfig(int length)
	{
	}

	public bool Validate(string tag)
	{
		return false;
	}
}
