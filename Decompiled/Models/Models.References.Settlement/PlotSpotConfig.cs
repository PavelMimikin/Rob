using References.Attributes;

namespace Models.References.Settlement;

[BinarySerializable]
public class PlotSpotConfig
{
	public int MaxPresetsCount { get; }

	public int EmptyPresetIndex { get; }

	public int MaxSpotsCount { get; }

	public int EmptySpotIndex { get; }

	public PlotSpotConfig(int maxPresetsCount, int emptyPresetIndex, int maxSpotsCount, int emptySpotIndex)
	{
	}
}
