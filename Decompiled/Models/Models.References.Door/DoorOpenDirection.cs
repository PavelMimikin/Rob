using System;
using References.Attributes;

namespace Models.References.Door;

[Flags]
[BinarySerializable]
public enum DoorOpenDirection : byte
{
	OnlyForward = 1,
	OnlyBackward = 2,
	BothSides = OnlyForward | OnlyBackward
}
