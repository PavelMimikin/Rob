using References.Attributes;

namespace Models.References.Map;

[BinarySerializable]
public class MinimapConfig
{
	public int AngleSectorsCount { get; }

	public MinimapConfig(int angleSectorsCount)
	{
	}
}
