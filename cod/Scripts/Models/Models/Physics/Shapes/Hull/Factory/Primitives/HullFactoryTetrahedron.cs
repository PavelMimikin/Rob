using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Hull;
using Unity.Mathematics;

namespace Models.Physics.Shapes.Hull.Factory.Primitives
{
	public static class HullFactoryTetrahedron
	{
		public static void BuildTetrahedronHull(ref HullShapeData hull, [In][IsReadOnly] ref float3 a, [In][IsReadOnly] ref float3 b, [In][IsReadOnly] ref float3 c, [In][IsReadOnly] ref float3 d)
		{
		}

		private static void AssertTetrahedronParams([In][IsReadOnly] ref float3 a, [In][IsReadOnly] ref float3 b, [In][IsReadOnly] ref float3 c, [In][IsReadOnly] ref float3 d)
		{
		}
	}
}
