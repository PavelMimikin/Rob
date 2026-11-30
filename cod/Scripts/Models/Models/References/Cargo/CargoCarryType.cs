using References.Attributes;

namespace Models.References.Cargo
{
	[BinarySerializable]
	public enum CargoCarryType : byte
	{
		Arms = 0,
		Hands = 1,
		Bushes = 2
	}
}
