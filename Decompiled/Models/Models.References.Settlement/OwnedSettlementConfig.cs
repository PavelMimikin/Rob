using References.Attributes;

namespace Models.References.Settlement;

[BinarySerializable]
public class OwnedSettlementConfig
{
	public int MaxCount { get; }

	public OwnedSettlementConfig(int maxCount)
	{
	}
}
