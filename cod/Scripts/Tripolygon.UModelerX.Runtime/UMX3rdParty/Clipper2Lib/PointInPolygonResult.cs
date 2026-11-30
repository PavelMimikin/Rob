using System;

namespace UMX3rdParty.Clipper2Lib
{
	[Flags]
	public enum PointInPolygonResult
	{
		IsOn = 0,
		IsInside = 1,
		IsOutside = 2
	}
}
