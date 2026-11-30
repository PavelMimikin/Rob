using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct UnityMaterialObjectLink
	{
		[Key(0)]
		public UnityObjectLink materialObjectLink;

		public void Serialize(Material materialObject)
		{
		}

		public void Deserialize(out Material materialObject)
		{
			materialObject = null;
		}
	}
}
