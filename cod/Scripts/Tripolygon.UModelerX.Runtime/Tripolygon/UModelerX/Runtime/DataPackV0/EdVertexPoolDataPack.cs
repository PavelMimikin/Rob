using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct EdVertexPoolDataPack
	{
		[Key(0)]
		public int[] edge;

		[Key(1)]
		public EEdRenderableFlag[] renderableFlags;

		[Key(2)]
		public Vector3[] positions;

		[Key(3)]
		public Color32[] colors;

		[Key(4)]
		public BoneWeightDataPack[] boneWeights;

		[Key(5)]
		public EActivateBuffer activateBuffer;

		public void Serialize(EdVertexPool vertexPool)
		{
		}

		internal void Deserialize(EdVertexPool vertexPool)
		{
		}
	}
}
