using References.Attributes;

namespace Models.References.PointOfInterest;

[BinarySerializable]
public class PointOfInterestConfig
{
	public long UseTime { get; }

	public PointOfInterestConfig(long useTime)
	{
	}
}
