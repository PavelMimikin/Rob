using System;
using Unity.Collections;

namespace Models.MathUtils.EPAData
{
	public struct EPACacheData
	{
		public NativeList<EPAPolytopeFace> Faces;

		public NativeList<EPAPolytopeVertex> Vertices;

		public NativeHashSet<ValueTuple<int, int>> Edges;

		public void Dispose()
		{
		}
	}
}
