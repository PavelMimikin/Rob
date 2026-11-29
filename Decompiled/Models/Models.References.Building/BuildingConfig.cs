using References.Attributes;

namespace Models.References.Building;

[BinarySerializable]
public class BuildingConfig
{
	public long ProlongResetTime { get; }

	public int MaxResetEmptyAttemptsCount { get; }

	public BuildingConfig(long prolongResetTime, int maxResetEmptyAttemptsCount)
	{
	}
}
