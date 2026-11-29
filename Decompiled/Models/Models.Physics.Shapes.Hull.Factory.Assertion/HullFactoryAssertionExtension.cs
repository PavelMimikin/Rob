using System;
using System.Collections.Generic;
using System.Diagnostics;
using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.Physics.Shapes.Hull.Factory.Assertion;

public static class HullFactoryAssertionExtension
{
	private static readonly HashSet<(int, int)> _assertEdges;

	[Conditional("DEVELOP")]
	public static void AssertVerticesDefData(in Span<float3> verticesDefData)
	{
	}

	[Conditional("DEVELOP")]
	public static void AssertFacesDefData(int vertexCount, in Span<HullFaceDefData> facesDefData, in Span<int> facesDefVerticesData)
	{
	}
}
