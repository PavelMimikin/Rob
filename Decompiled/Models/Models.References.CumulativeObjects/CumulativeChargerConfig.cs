using References.Attributes;

namespace Models.References.CumulativeObjects;

[BinarySerializable]
public class CumulativeChargerConfig
{
	public long InteractTime { get; }

	public CumulativeChargerConfig(long interactTime)
	{
	}
}
