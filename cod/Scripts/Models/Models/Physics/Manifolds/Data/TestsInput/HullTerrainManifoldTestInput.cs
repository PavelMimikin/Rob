using System.Numerics;
using Models.Physics.Shapes.Hull;

namespace Models.Physics.Manifolds.Data.TestsInput
{
	public struct HullTerrainManifoldTestInput
	{
		public Vector3 Position1;

		public Quaternion Orientation1;

		public HullDataPointer Hull1;

		public byte SurfaceType1;

		public Vector3 TerrainPosition;

		public float TerrainSizeX;

		public float TerrainSizeZ;

		public int TerrainVerticesCountX;

		public int TerrainVerticesCountZ;

		public float[] TerrainHeightData;

		public byte[] TerrainSurfaceTypeData;

		public float[] TerrainEdgeAnglesData;
	}
}
