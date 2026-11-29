using System;
using System.Collections.Generic;
using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.Physics.Shapes.Hull.Factory.Common;

public static class HullFactoryShapeBuilderFromDefData
{
	private static readonly Dictionary<(int, int), int> _edgePointers;

	public static void BuildHull(ref HullShapeData hull, in Span<float3> verticesDefData, in Span<HullFaceDefData> facesDefData, in Span<int> facesDefVerticesData)
	{
	}
}
