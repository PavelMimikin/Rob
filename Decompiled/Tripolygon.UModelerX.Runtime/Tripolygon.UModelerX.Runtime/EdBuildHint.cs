using System;

namespace Tripolygon.UModelerX.Runtime;

[Flags]
public enum EdBuildHint : byte
{
	None = 0,
	Positions = 1,
	UVs = 2,
	Materials = 8,
	Weight = 0x10,
	Colors = 0x20,
	Indices = 0x40,
	Transform = 0x80,
	MeshAll = Positions | UVs | Weight | Colors,
	All = byte.MaxValue
}
