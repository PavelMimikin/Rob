using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.Physics.Shapes.Hull.Factory.Assertion
{
	public static class HullFactoryAssertionExtension
	{
		private static readonly HashSet<ValueTuple<int, int>> _assertEdges;

		[Conditional("DEVELOP")]
		public static void AssertVerticesDefData([In][IsReadOnly] ref Span<float3> verticesDefData)
		{
		}

		[Conditional("DEVELOP")]
		public static void AssertFacesDefData(int vertexCount, [In][IsReadOnly] ref Span<HullFaceDefData> facesDefData, [In][IsReadOnly] ref Span<int> facesDefVerticesData)
		{
		}
	}
}
