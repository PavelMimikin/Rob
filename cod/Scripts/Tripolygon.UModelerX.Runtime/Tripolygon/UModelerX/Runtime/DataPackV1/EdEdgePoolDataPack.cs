using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct EdEdgePoolDataPack
	{
		[Key(0)]
		public int[] v0;

		[Key(1)]
		public int[] v1;

		[Key(2)]
		public int[] loop;

		[Key(3)]
		public int[] v0DLPrevEdge;

		[Key(4)]
		public int[] v0DLNextEdge;

		[Key(5)]
		public int[] v1DLPrevEdge;

		[Key(6)]
		public int[] v1DLNextEdge;

		[Key(7)]
		public EEdRenderableFlag[] renderableFlags;

		public void Serialize(EdEdgePool edgePool)
		{
		}

		internal void Deserialize(EdEdgePool edgePool)
		{
		}
	}
}
