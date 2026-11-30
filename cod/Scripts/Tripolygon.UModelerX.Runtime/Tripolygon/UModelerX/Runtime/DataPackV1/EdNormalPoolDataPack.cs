using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct EdNormalPoolDataPack
	{
		[Key(0)]
		public int[] loopID;

		[Key(1)]
		public Quaternion[] normal;

		public void Serialize(EdNormalPool edNormalPool)
		{
		}

		internal void Deserialize(EdNormalPool normalPool)
		{
		}
	}
}
