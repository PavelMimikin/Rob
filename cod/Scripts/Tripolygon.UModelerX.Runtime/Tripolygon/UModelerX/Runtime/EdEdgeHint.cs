using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[Flags]
	public enum EdEdgeHint : byte
	{
		None = 0,
		Positions = 1,
		Indices = 0x40,
		All = byte.MaxValue
	}
}
