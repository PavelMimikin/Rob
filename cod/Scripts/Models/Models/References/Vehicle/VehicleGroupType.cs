using References.Attributes;

namespace Models.References.Vehicle
{
	[BinarySerializable]
	public enum VehicleGroupType : byte
	{
		Default = 0,
		Police = 1
	}
}
