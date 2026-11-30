using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.Physics.Shapes.Hull.Factory.Common
{
	public static class HullFactoryShapeBuilderFromDefData
	{
		private static readonly Dictionary<ValueTuple<int, int>, int> _edgePointers;

		public static void BuildHull(ref HullShapeData hull, [In][IsReadOnly] ref Span<float3> verticesDefData, [In][IsReadOnly] ref Span<HullFaceDefData> facesDefData, [In][IsReadOnly] ref Span<int> facesDefVerticesData)
		{
		}
	}
}
