using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct EdFacePoolDataPack
	{
		[Key(0)]
		public int[] entryLoop;

		[Key(1)]
		public int[] entryHole;

		[Key(2)]
		public EEdRenderableFlag[] renderableFlags;

		[Key(3)]
		public int[] smoothingMask;

		[Key(5)]
		public int[] matID;

		public void Serialize(EdFacePool facePool)
		{
		}

		internal void Deserialize(EdFacePool facePool)
		{
		}
	}
}
