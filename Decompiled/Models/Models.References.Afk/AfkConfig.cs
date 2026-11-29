using References.Attributes;

namespace Models.References.Afk;

[BinarySerializable]
public class AfkConfig
{
	public long AfkTimeToLeave { get; }

	public AfkConfig(long afkTimeToLeave)
	{
	}
}
