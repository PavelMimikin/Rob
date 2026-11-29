using References.Attributes;

namespace Models.References.HoldingCell;

[BinarySerializable]
public class HoldingCellConfig
{
	public long DetentionDuration { get; }

	public HoldingCellConfig(long detentionDuration)
	{
	}
}
