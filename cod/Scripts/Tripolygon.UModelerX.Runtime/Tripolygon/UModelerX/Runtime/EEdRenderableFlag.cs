using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Flags]
	public enum EEdRenderableFlag
	{
		None = 0,
		Selected = 1,
		Highlighted = 2,
		Poly2Tri = 4,
		UVSeam = 8,
		SharpSeam = 0x10
	}
}
