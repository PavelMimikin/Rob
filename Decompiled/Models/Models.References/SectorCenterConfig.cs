using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class SectorCenterConfig
{
	public bool MatchmakingEnabled { get; }

	public SectorCenterConfig(bool matchmakingEnabled)
	{
	}
}
