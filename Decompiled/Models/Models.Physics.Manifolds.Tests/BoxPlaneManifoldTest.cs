using System;
using System.Numerics;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Tests;

public static class BoxPlaneManifoldTest
{
	public const int MaxContactsCount = 4;

	public static int Test(in Vector3 position1, in Quaternion orientation1, float width1, float height1, float length1, byte surfaceType1, float margin1, in Vector3 position2, in Vector3 normal2, byte surfaceType2, int maxc, in Span<ManifoldPoint> manifolds)
	{
		return 0;
	}
}
