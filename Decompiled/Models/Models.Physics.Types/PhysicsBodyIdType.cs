using References.Attributes;

namespace Models.Physics.Types;

[BinarySerializable]
public enum PhysicsBodyIdType : byte
{
	BakedStatic,
	RuntimeStatic,
	RuntimeDynamic
}
