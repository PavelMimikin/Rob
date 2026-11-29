using References.Attributes;

namespace Models.References.Clan;

[BinarySerializable]
public class ClanAnnouncementConfig
{
	public int MaxLength { get; }

	public ClanAnnouncementConfig(int maxLength)
	{
	}
}
