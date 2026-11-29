using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class ArmorConfig
{
	public int SegmentAmount { get; }

	public ArmorConfig(int segmentAmount)
	{
	}

	public int CalculateRestoredAmount(int segmentsToAdd, int currentAmount, int maxSegmentsCount)
	{
		return 0;
	}
}
