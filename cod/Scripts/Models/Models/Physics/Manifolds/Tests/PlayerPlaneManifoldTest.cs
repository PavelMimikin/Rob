using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Tests
{
	public static class PlayerPlaneManifoldTest
	{
		public static int Test([In][IsReadOnly] ref Vector3 position1, float length1, float radius1, byte surfaceType1, float margin1, [In][IsReadOnly] ref Vector3 planePoint, [In][IsReadOnly] ref Vector3 planeNormal, byte surfaceType2, [In][IsReadOnly] ref Span<ManifoldPoint> manifolds)
		{
			return 0;
		}
	}
}
