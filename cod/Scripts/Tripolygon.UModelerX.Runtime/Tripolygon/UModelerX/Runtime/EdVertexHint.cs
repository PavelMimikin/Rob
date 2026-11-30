using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[Flags]
	public enum EdVertexHint : byte
	{
		None = 0,
		Positions = 1,
		BoneWeight = 0x10,
		EdgeTopology = 0x40,
		All = byte.MaxValue
	}
}
