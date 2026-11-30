using References.Attributes;

namespace Models.Physics.Types
{
	[BinarySerializable]
	public enum PhysicsBodyIdType : byte
	{
		BakedStatic = 0,
		RuntimeStatic = 1,
		RuntimeDynamic = 2
	}
}
