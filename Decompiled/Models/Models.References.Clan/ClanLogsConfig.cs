using References.Attributes;

namespace Models.References.Clan;

[BinarySerializable]
public class ClanLogsConfig
{
	public int MaxDataLength { get; }

	public ClanLogsConfig(int maxDataLength)
	{
	}
}
