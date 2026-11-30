using System.Numerics;

namespace Models.Physics.Manifolds.Data.TestsInput
{
	public struct RoundedBoxTerrainManifoldTestInput
	{
		public Vector3 Position1;

		public Quaternion Orientation1;

		public Vector3 Size1;

		public float RoundRadius1;

		public byte SurfaceType1;

		public Vector3 TerrainPosition;

		public float TerrainSizeX;

		public float TerrainSizeZ;

		public int TerrainVerticesCountX;

		public int TerrainVerticesCountZ;

		public float[] TerrainHeightData;

		public byte[] TerrainSurfaceTypeData;
	}
}
