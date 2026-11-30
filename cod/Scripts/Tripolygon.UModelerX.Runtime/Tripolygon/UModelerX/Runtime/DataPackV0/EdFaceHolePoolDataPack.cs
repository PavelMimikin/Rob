using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct EdFaceHolePoolDataPack
	{
		[Key(0)]
		public int[] face;

		[Key(1)]
		public int[] entryLoop;

		[Key(2)]
		public int[] nextHole;

		[Key(3)]
		public int[] prevHole;

		public void Serialize(EdFaceHolePool faceHolePool)
		{
		}

		internal void Deserialize(EdFaceHolePool faceHolePool)
		{
		}
	}
}
