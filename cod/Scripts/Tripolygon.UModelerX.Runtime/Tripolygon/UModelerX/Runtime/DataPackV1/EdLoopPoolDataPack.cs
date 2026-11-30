using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct EdLoopPoolDataPack
	{
		[Key(0)]
		public int[] vertex;

		[Key(1)]
		public int[] edge;

		[Key(2)]
		public int[] face;

		[Key(3)]
		public int[] uv;

		[Key(4)]
		public int[] faceHole;

		[Key(5)]
		public int[] radialPrev;

		[Key(6)]
		public int[] radialNext;

		[Key(7)]
		public int[] loopPrev;

		[Key(8)]
		public int[] loopNext;

		[Key(9)]
		public int[] multiUVChannels;

		[Key(10)]
		public int[] multiUVIDs;

		public void Serialize(EdLoopPool loopPool)
		{
		}

		internal void Deserialize(EdLoopPool loopPool)
		{
		}
	}
}
