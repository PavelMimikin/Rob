using References.Attributes;

namespace Models.References.LootableObjectGroup;

[BinarySerializable]
public class LootableObjectGroupResetSettingsDescription
{
	public long ResetTime { get; }

	public long ProlongResetTime { get; }

	public LootableObjectGroupResetSettingsDescription(long resetTime, long prolongResetTime)
	{
	}
}
