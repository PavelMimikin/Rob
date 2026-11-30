using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[Flags]
	public enum EdFaceHint : byte
	{
		None = 0,
		Plane = 1,
		BoundBox = 2,
		Triangles = 4,
		UVIsland = 8,
		UVBoundBox = 0x10,
		All = byte.MaxValue
	}
}
