using References.Attributes;

namespace Models.References.FirstAidCabinet;

[BinarySerializable]
public class FirstAidCabinetConfig
{
	public long InteractTime { get; }

	public FirstAidCabinetConfig(long interactTime)
	{
	}
}
