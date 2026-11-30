using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct EdUVPoolDataPack
	{
		[Key(0)]
		public int[] vertex;

		[Key(1)]
		public Vector2[] uvs;

		public void Serialize(EdUVPool uvPool)
		{
		}

		internal void Deserialize(EdUVPool uvPool)
		{
		}
	}
}
