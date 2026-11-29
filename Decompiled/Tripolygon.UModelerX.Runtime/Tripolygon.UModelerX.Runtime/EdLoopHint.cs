using System;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
[Flags]
public enum EdLoopHint : byte
{
	None = 0,
	Positions = 1,
	UVs = 2,
	Materials = 8,
	BoneWeight = 0x10,
	Colors = 0x20,
	Indices = 0x40,
	MeshAll = Positions | UVs | BoneWeight | Colors,
	All = byte.MaxValue
}
