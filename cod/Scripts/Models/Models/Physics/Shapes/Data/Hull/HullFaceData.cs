using References.Attributes;

namespace Models.Physics.Shapes.Data.Hull
{
	[BinarySerializable]
	public struct HullFaceData
	{
		public int EdgesPtr;

		public int VertexCount;
	}
}
