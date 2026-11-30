using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct EdFaceTriangulationHintDataPack
	{
		[Key(0)]
		public int faceID;

		[Key(1)]
		public int[] v0Collection;

		[Key(2)]
		public int[] v1Collection;

		public void Serialize(EdFaceTriangulationHint faceTriangulationHint)
		{
		}

		public EdFaceTriangulationHint Deserialize()
		{
			return default(EdFaceTriangulationHint);
		}
	}
}
