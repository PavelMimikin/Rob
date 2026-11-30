using References.Attributes;

namespace Models.Physics.Shapes.Data.Hull
{
	[BinarySerializable]
	public struct HullHalfEdgeData
	{
		public int PrevPtr;

		public int NextPtr;

		public int TwinPtr;

		public int OriginVertexPtr;

		public int FacePtr;
	}
}
