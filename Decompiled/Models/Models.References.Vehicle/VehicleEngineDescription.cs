using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle;

[BinarySerializable]
public class VehicleEngineDescription : MyEnumItem
{
	public long StartDuration { get; }

	public long StopDuration { get; }

	public float MinNormalizedSpeedForHandling { get; }

	public VehicleEngineDescription(string id, int index, long startDuration, long stopDuration, float minNormalizedSpeedForHandling)
		: base(null, 0)
	{
	}
}
