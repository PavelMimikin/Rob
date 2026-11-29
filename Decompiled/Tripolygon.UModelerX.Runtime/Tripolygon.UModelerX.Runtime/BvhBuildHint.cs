using System;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
[Flags]
public enum BvhBuildHint : byte
{
	None = 0,
	Vertex = 1,
	Edge = 2,
	Face = 4,
	ALL = Vertex | Edge | Face
}
