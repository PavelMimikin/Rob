using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct UnityTextureObjectLink
	{
		[Key(0)]
		public UnityObjectLink materialObjectLink;

		public void Serialize(Texture textureObject)
		{
		}

		public void Deserialize(out Texture textureObject)
		{
			textureObject = null;
		}
	}
}
